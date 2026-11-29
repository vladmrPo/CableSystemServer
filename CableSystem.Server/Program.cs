using Microsoft.EntityFrameworkCore;
using CableSystem.Server.Data;
using CableSystem.Server.Services;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.WebHost.UseUrls("http://localhost:5170");

// Добавляем поддержку JSON (игнорируем циклы, если будут)
builder.Services.AddControllers()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;        
    });

builder.Services.AddDbContext<AppDbContext>(OptionsBuilderConfigurationExtensions =>
OptionsBuilderConfigurationExtensions.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Настройка CORS (чтобы браузер не блокировал запросы)
builder.Services.AddCors(options => options.AddPolicy("AllowAll",
    p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
builder.Services.AddScoped<IMaterialRegistryService, MaterialRegistryService>();
builder.Services.AddScoped<IProjectAvailableMaterialsService, ProjectAvailableMaterialsService>();
builder.Services.AddScoped<IProjectMaterialsService, ProjectMaterialsService>();
builder.Services.AddScoped<IExportExcelReport2Service, ExportExcelReport2Service>();
builder.Services.AddScoped<ICatalogService, CatalogService>();


var app = builder.Build();

app.UseCors("AllowAll");

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

try
{
    Log.Information("Сервер CableSystem успешно запускается...");
app.Run();
}
catch(Exception ex)
{
    Log.Fatal(ex, "Критическая ошибка при запуске сервера");
}
finally
{
    Log.CloseAndFlush();
}
