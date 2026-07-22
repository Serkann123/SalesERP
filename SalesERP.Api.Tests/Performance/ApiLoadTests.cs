using System.Collections.Concurrent;
using System.Diagnostics;
using SalesERP.Api.Tests.Infrastructure;

namespace SalesERP.Api.Tests.Performance;

public sealed class ApiLoadTests : IClassFixture<SalesErpApiFactory>
{
    private readonly SalesErpApiFactory _factory;
    public ApiLoadTests(SalesErpApiFactory factory) => _factory = factory;

    [Fact]
    [Trait("Category", "Performance")]
    public async Task CategoryRead_50ConcurrentRequests_AllSucceed()
    {
        using var client = _factory.CreateAuthenticatedClient();
        var durations = new ConcurrentBag<long>();

        var requests = Enumerable.Range(0, 50).Select(async _ =>
        {
            var timer = Stopwatch.StartNew();
            var response = await client.GetAsync("/api/Category?page=1&pageSize=20");
            timer.Stop();
            durations.Add(timer.ElapsedMilliseconds);
            return response;
        });

        var responses = await Task.WhenAll(requests);

        responses.Should().OnlyContain(x => x.IsSuccessStatusCode);
        Percentile(durations, 0.95).Should().BeLessThan(2_000,
            "yerel entegrasyon ortaminda p95 API gecikmesi 2 saniyeyi asmamalidir");
    }

    [Fact]
    [Trait("Category", "Load")]
    public async Task SustainedReadLoad_ProducesNoServerErrors()
    {
        if (Environment.GetEnvironmentVariable("SALESERP_RUN_LOAD_TESTS") != "1")
            return; // Uzun senaryo CI ve gelistirici tarafinda bilincli olarak acilir.

        using var client = _factory.CreateAuthenticatedClient();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var errors = new ConcurrentBag<int>();
        long completed = 0;

        var workers = Enumerable.Range(0, 20).Select(async _ =>
        {
            while (!timeout.IsCancellationRequested)
            {
                try
                {
                    var response = await client.GetAsync("/api/Product?page=1&pageSize=25", timeout.Token);
                    if ((int)response.StatusCode >= 500) errors.Add((int)response.StatusCode);
                    Interlocked.Increment(ref completed);
                }
                catch (OperationCanceledException) when (timeout.IsCancellationRequested) { }
            }
        });

        await Task.WhenAll(workers);
        completed.Should().BeGreaterThan(100);
        errors.Should().BeEmpty();
    }

    private static long Percentile(IEnumerable<long> source, double percentile)
    {
        var values = source.OrderBy(x => x).ToArray();
        return values[(int)Math.Ceiling(percentile * values.Length) - 1];
    }
}
