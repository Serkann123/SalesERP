using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SalesERP.Api.Mappings;
using SalesERP.Business.Validators.CategoryValidators;
using SalesERP.DataAccess.Concrete;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Veritabanı Bağlantısı
            services.AddDbContext<SalesERPContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                       .UseSnakeCaseNamingConvention());

            // 2. Katman Servisleri
            services.AddRepositoryServices();
            services.AddBusinessServices();

            // 3. AutoMapper
            services.AddAutoMapper(typeof(CategoryMapping).Assembly);

            // 4. FluentValidation
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<CreateCategoryValidator>();

            // 5. Kimlik Doğrulama & Yetkilendirme (Identity)
            services.AddIdentityCore<AppUser>()
                    .AddRoles<AppRole>()
                    .AddEntityFrameworkStores<SalesERPContext>();

            // 6. Temel API Servisleri
            services.AddControllers().AddJsonOptions(options =>
            {
                // Hem normal tarihler hem de boş geçilebilir (nullable) tarihler garantiye alınır
                options.JsonSerializerOptions.Converters.Add(new UniversalDateTimeConverter());
                options.JsonSerializerOptions.Converters.Add(new UniversalNullableDateTimeConverter());
            });

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
    }
}
