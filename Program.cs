using EstimateCalculator.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS — разрешаем запросы с фронта (Netlify / локальный файл)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<IMaterialService, MaterialService>();
builder.Services.AddSingleton<IWorkTypeService, WorkTypeService>();
builder.Services.AddScoped<IEstimateService, EstimateService>();

builder.Services.AddHttpClient<IWorkPlannerClient, WorkPlannerClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors();          // ← обязательно ДО MapControllers
app.UseAuthorization();
app.MapControllers();

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
app.Urls.Add($"http://0.0.0.0:{port}");

app.Run();