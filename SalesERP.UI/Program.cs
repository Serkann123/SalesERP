using SalesERP.UI.Authentication;
using SalesERP.UI.DependencyInjection;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);


// Servis kayıt kalabalığını önlemek için tüm yapılandırmalar Extension metotta tutulur
builder.Services.AddUiLayerServices(builder.Configuration);


var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                       ForwardedHeaders.XForwardedProto
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Error/ServerError");
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        var headers = context.Response.Headers;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";

        headers["Referrer-Policy"] =
            "strict-origin-when-cross-origin";

        headers["Permissions-Policy"] =
            "camera=(), microphone=(), geolocation=()";

        var connectSources = app.Environment.IsDevelopment()
            ? "'self' http://localhost:* https://localhost:* " +
              "ws://localhost:* wss://localhost:*"
            : "'self'";

        headers["Content-Security-Policy"] =
       "default-src 'self'; " +

       "script-src 'self' 'unsafe-inline' " +
           "https://cdnjs.cloudflare.com; " +

       "style-src 'self' 'unsafe-inline' " +
           "https://fonts.googleapis.com " +
           "https://cdnjs.cloudflare.com; " +

       "font-src 'self' data: " +
           "https://fonts.gstatic.com " +
           "https://cdnjs.cloudflare.com; " +

       "img-src * data: blob:; " +

       $"connect-src {connectSources}; " +

       "object-src 'none'; " +
       "base-uri 'self'; " +
       "form-action 'self'; " +
       "frame-ancestors 'none';";

        return Task.CompletedTask;
    });

    await next();
});
if (app.Configuration.GetValue("Deployment:UseHttpsRedirection", true))
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

app.UseRouting();

// 400 ve 500 arası tüm hataları (özellikle 404) buraya gönderir
app.UseStatusCodePagesWithReExecute("/Admin/Error/PageNotFound");

// Access token bittiyse önce refresh token ile yeniler.
app.UseMiddleware<TokenRefreshMiddleware>();

// Yeni veya mevcut access tokenı doğrular.
app.UseAuthentication();

// Kullanıcının rol ve yetkilerini kontrol eder.
app.UseAuthorization();

app.MapGet("/", () =>
    Results.Redirect("/Admin/Login/Index"));

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .AllowAnonymous();

app.Run();
