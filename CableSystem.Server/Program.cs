using Microsoft.EntityFrameworkCore;
using CableSystem.Server.Data;
using CableSystem.Server.Services;


var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5170");

// Добавляем поддержку JSON (игнорируем циклы, если будут)
builder.Services.AddControllers()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;        
    });

//builder.Services.AddControllers();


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

app.Run();
