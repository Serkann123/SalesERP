using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Extensions;
using SalesERP.UI.Mappings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("SalesERPAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7177/api/");
});

builder.Services.AddServiceExtensions();

builder.Services.AddDbContext<SalesERPContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddAutoMapper(typeof(UserMapiing).Assembly);


builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.Password.RequiredLength = 6; // en az 8 karakter
    options.Password.RequireUppercase = true; // küçük harf zorunlu
    options.Password.RequireLowercase = true; // büyük harf zorunlu
    options.Password.RequireDigit = true; // rakam zorunlu
    options.Password.RequireNonAlphanumeric = true; // özel karakterler zorunlý
})
    .AddEntityFrameworkStores<SalesERPContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Login/Index"; // Sadece bunu tut
    options.LogoutPath = "/Admin/Login/Logout"; // Varsa çýkýþ yolu
    options.ExpireTimeSpan = TimeSpan.FromDays(30); // 30 gün sonra cookieler silinsin
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
