using SalesERP.UI.Authentication;
using SalesERP.UI.Extensions;

var builder = WebApplication.CreateBuilder(args);


// Servis kayıt kalabalığını önlemek için tüm yapılandırmalar Extension metotta tutulur
builder.Services.AddUiLayerServices(builder.Configuration);


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Error/ServerError");
    app.UseHsts();
}

app.UseHttpsRedirection();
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

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
