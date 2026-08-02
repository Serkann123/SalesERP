using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using Testcontainers.PostgreSql;

namespace SalesERP.UI.E2ETests.Infrastructure;

public sealed class UiE2EFixture : IAsyncLifetime
{
#if DEBUG
    private const string BuildConfiguration = "Debug";
#else
    private const string BuildConfiguration = "Release";
#endif

    private const string Password = "UiE2E!12345";
    private const string SigningKey = "ui-e2e-signing-key-at-least-32-characters-long";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("saleserp_ui_e2e")
        .WithUsername("saleserp")
        .WithPassword("saleserp_ui_test_password")
        .Build();

    private readonly List<Process> _processes = [];
    private readonly ConcurrentQueue<string> _serverLog = new();
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private string? _storageStatePath;

    public string Root { get; private set; } = null!;
    public string ApiUrl { get; private set; } = null!;
    public string UiUrl { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Root = FindSolutionRoot();
        await _postgres.StartAsync();
        await PrepareDatabase();

        ApiUrl = $"http://127.0.0.1:{FreePort()}";
        UiUrl = $"https://localhost:{FreePort()}";

        _processes.Add(Start("SalesERP.Api/SalesERP.Api.csproj", ApiUrl, new()
        {
            ["ConnectionStrings__DefaultConnection"] = _postgres.GetConnectionString(),
            ["Jwt__Issuer"] = "SalesERP.Api",
            ["Jwt__Audience"] = "SalesERP.Clients",
            ["Jwt__SigningKey"] = SigningKey
        }));

        await WaitUntilReady(ApiUrl + "/api/Category", HttpStatusCode.Unauthorized);

        _processes.Add(Start("SalesERP.UI/SalesERP.UI.csproj", UiUrl, new()
        {
            ["ConnectionStrings__DefaultConnection"] = _postgres.GetConnectionString(),
            ["ApiSettings__BaseUrl"] = ApiUrl + "/api/",
            ["Jwt__Issuer"] = "SalesERP.Api",
            ["Jwt__Audience"] = "SalesERP.Clients",
            ["Jwt__SigningKey"] = SigningKey
        }));

        await WaitUntilReady(UiUrl + "/Admin/Login/Index", HttpStatusCode.OK);

        InstallChromiumIfNeeded();
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Headless = false,
            SlowMo = 500
        });

        await CreateAuthenticatedStorageState();
    }

    public async Task<UiBrowserSession> NewAuthenticatedPageAsync(
        int width = 1440, int height = 1000)
    {
        var context = await _browser!.NewContextAsync(new()
        {
            BaseURL = UiUrl,
            StorageStatePath = _storageStatePath,
            IgnoreHTTPSErrors = true,
            ViewportSize = new() { Width = width, Height = height }
        });

        return await UiBrowserSession.Create(context);
    }

    public async Task<UiBrowserSession> NewAnonymousPageAsync()
    {
        var context = await _browser!.NewContextAsync(new()
        {
            BaseURL = UiUrl,
            IgnoreHTTPSErrors = true,
            ViewportSize = new() { Width = 1440, Height = 1000 }
        });

        return await UiBrowserSession.Create(context);
    }

    public async Task DisposeAsync()
    {
        if (_browser is not null)
            await _browser.DisposeAsync();

        _playwright?.Dispose();

        foreach (var process in _processes.AsEnumerable().Reverse())
        {
            try
            {
                if (!process.HasExited)
                    process.Kill(true);
            }
            catch { }

            process.Dispose();
        }

        await _postgres.DisposeAsync();

        if (_storageStatePath is not null && File.Exists(_storageStatePath))
            File.Delete(_storageStatePath);
    }

    private async Task PrepareDatabase()
    {
        var options = new DbContextOptionsBuilder<SalesERPContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .UseSnakeCaseNamingConvention()
            .Options;

        await using var db = new SalesERPContext(options);
        await db.Database.MigrateAsync();

        var admin = await db.Users.IgnoreQueryFilters()
            .SingleAsync(x => x.Id == 1);

        admin.PasswordHash = new PasswordHasher<AppUser>()
            .HashPassword(admin, Password);

        admin.SecurityStamp = Guid.NewGuid().ToString();
        admin.Status = true;

        await db.SaveChangesAsync();
        await UiE2ETestDataSeeder.SeedAsync(db);
    }

    private Process Start(
        string project,
        string url,
        Dictionary<string, string> settings)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        start.ArgumentList.Add("run");
        start.ArgumentList.Add("--no-build");
        start.ArgumentList.Add("--no-launch-profile");
        start.ArgumentList.Add("--configuration");
        start.ArgumentList.Add(BuildConfiguration);
        start.ArgumentList.Add("--project");
        start.ArgumentList.Add(Path.Combine(Root, project));

        start.Environment["ASPNETCORE_URLS"] = url;
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        start.Environment["DOTNET_ENVIRONMENT"] = "Development";

        foreach (var setting in settings)
            start.Environment[setting.Key] = setting.Value;

        var process = Process.Start(start)
            ?? throw new InvalidOperationException(
                $"Uygulama başlatılamadı: {project}");

        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data is not null)
                _serverLog.Enqueue(e.Data);
        };

        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is not null)
                _serverLog.Enqueue(e.Data);
        };

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return process;
    }

    private async Task WaitUntilReady(
        string url,
        HttpStatusCode expected)
    {
        using var client = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });

        for (var attempt = 0; attempt < 120; attempt++)
        {
            try
            {
                using var response = await client.GetAsync(url);

                if (response.StatusCode == expected)
                    return;
            }
            catch { }

            await Task.Delay(250);
        }

        throw new TimeoutException(
            $"Sunucu hazır olmadı: {url}\n" +
            string.Join(Environment.NewLine, _serverLog.TakeLast(80)));
    }

    private async Task CreateAuthenticatedStorageState()
    {
        var context = await _browser!.NewContextAsync(new()
        {
            BaseURL = UiUrl,
            IgnoreHTTPSErrors = true
        });

        var page = await context.NewPageAsync();

        await page.GotoAsync("/Admin/Login/Index", new()
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 30_000
        });

        await page.Locator("input[name='UserName']").FillAsync("admin");
        await page.Locator("#loginPasswordInput").FillAsync(Password);

        await page.GetByRole(
                AriaRole.Button,
                new() { Name = "Giriş Yap" })
            .ClickAsync();

        await page.WaitForURLAsync(
            "**/Admin/Dashboard**",
            new() { Timeout = 30_000 });

        _storageStatePath = Path.Combine(
            Path.GetTempPath(),
            $"saleserp-ui-state-{Guid.NewGuid():N}.json");

        await context.StorageStateAsync(new()
        {
            Path = _storageStatePath
        });

        await context.DisposeAsync();
    }

    private static void InstallChromiumIfNeeded()
    {
        var result = Microsoft.Playwright.Program.Main(
            ["install", "chromium"]);

        if (result != 0)
            throw new InvalidOperationException(
                "Playwright Chromium kurulamadı.");
    }

    private static int FreePort()
    {
        var listener = new TcpListener(
            IPAddress.Loopback, 0);

        listener.Start();

        var port = ((IPEndPoint)listener.LocalEndpoint).Port;

        listener.Stop();

        return port;
    }

    private static string FindSolutionRoot()
    {
        var directory = new DirectoryInfo(
            AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(
                    directory.FullName,
                    "SalesERP.sln")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            "SalesERP.sln bulunamadı.");
    }
}

public sealed class UiBrowserSession : IAsyncDisposable
{
    private readonly IBrowserContext _context;
    private readonly ConcurrentQueue<string> _errors = new();

    public IPage Page { get; }

    private UiBrowserSession(
        IBrowserContext context,
        IPage page)
    {
        _context = context;
        Page = page;

        page.PageError += (_, error) =>
            _errors.Enqueue("pageerror: " + error);

        page.Console += (_, message) =>
        {
            if (message.Type == "error")
                _errors.Enqueue("console: " + message.Text);
        };

        page.RequestFailed += (_, request) =>
        {
            if (Uri.TryCreate(
                    request.Url,
                    UriKind.Absolute,
                    out var uri) &&
                uri.Host is "127.0.0.1" or "localhost")
            {
                _errors.Enqueue(
                    $"request: {request.Method} " +
                    $"{request.Url} {request.Failure}");
            }
        };
    }

    public static async Task<UiBrowserSession> Create(
        IBrowserContext context)
    {
        return new UiBrowserSession(
            context,
            await context.NewPageAsync());
    }

    public void AssertNoBrowserErrors()
    {
        _errors
            .Where(x => !x.Contains(
                "favicon",
                StringComparison.OrdinalIgnoreCase))
            .Should()
            .BeEmpty(
                "UI sayfasında JavaScript, console veya asset hatası olmamalıdır");
    }

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}
