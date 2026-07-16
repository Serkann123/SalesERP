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

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
