using SalesERP.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL tarih ve saat davranýþýný eski sürümle uyumlu hale getirmek için aþaðýdaki satýr eklenir
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Servis kayýt kalabalýðýný önlemek için tüm yapýlandýrmalar Extension metotta tutulur
builder.Services.AddApiServices(builder.Configuration);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
