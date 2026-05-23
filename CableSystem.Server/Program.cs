using Microsoft.EntityFrameworkCore;
using CableSystem.Server.Data;
using CableSystem.Server.Services;


var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5170");

// Добавляем поддержку JSON (игнорируем циклы, если будут)
builder.Services.AddControllers()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        // Если хотите оставить имена полей как в C# (CableTag), раскомментируйте строку ниже:
        // options.JsonSerializerOptions.PropertyNamingPolicy = null; 
    });

builder.Services.AddControllers();


builder.Services.AddDbContext<AppDbContext>(OptionsBuilderConfigurationExtensions =>
OptionsBuilderConfigurationExtensions.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Настройка CORS (чтобы браузер не блокировал запросы)
builder.Services.AddCors(options => options.AddPolicy("AllowAll",
    p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
builder.Services.AddScoped<IMaterialRegistryService, MaterialRegistryService>();

var app = builder.Build();

app.UseCors("AllowAll");

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

//app.MapGet("/", () => "Сервер CableSystem запущен и ждет данные!");

app.Run();
