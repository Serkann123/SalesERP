using SalesERP.Api.Extensions;
using System.Globalization;


CultureInfo.DefaultThreadCurrentCulture =
    CultureInfo.InvariantCulture;

CultureInfo.DefaultThreadCurrentUICulture =
    CultureInfo.GetCultureInfo("tr-TR");

var builder = WebApplication.CreateBuilder(args);

// Servis kayýt kalabalýðýný önlemek için tüm yapýlandýrmalar Extension metotta tutulur
builder.Services.AddApiServices(builder.Configuration);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

else
{
    app.UseHsts();
}

// API güvenlik baþlýklarý
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        var headers = context.Response.Headers;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["Referrer-Policy"] = "no-referrer";
        headers["Permissions-Policy"] =
            "camera=(), microphone=(), geolocation=()";

        if (!context.Request.Path.StartsWithSegments("/swagger"))
        {
            headers["Content-Security-Policy"] =
                "default-src 'none'; frame-ancestors 'none';";
        }

        return Task.CompletedTask;
    });

    await next();
});


app.UseHttpsRedirection();

app.UseCors("UiCorsPolicy");
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
