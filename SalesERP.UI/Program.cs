using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Extensions;
using SalesERP.UI.Mappings;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.Validators.CategoryValidator;
using SalesERP.UI.ViewModel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("SalesERPAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7177/api/");
});

builder.Services.AddServiceExtensions();

builder.Services.AddDbContext<SalesERPContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    .UseSnakeCaseNamingConvention());

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCategoryValidator>();


builder.Services.AddAutoMapper(typeof(UserMapiing).Assembly);

builder.Services.AddSingleton<ILocationProvider, LocationProvider>();
builder.Services.AddSingleton<IHashProvider, HashProvider>();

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

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOrManager", policy =>
    {
        policy.RequireRole("Admin", "Manager");
    });

    options.AddPolicy("OnlyAdmin", policy =>
    {
        policy.RequireRole("Admin");
    });

    options.AddPolicy("SuperAdminOnly", policy =>
        policy.RequireRole("Admin"));

    // Hem saha ekibi hem de yöneticiler FieldSales alanýna eriþebilir
    options.AddPolicy("AdminOrFieldSales", policy =>
    {
        policy.RequireRole("Admin", "SalesRepresentative");
    });
});

builder.Services.Configure<FileUploadOptions>(
    builder.Configuration.GetSection("FileUpload"));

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
