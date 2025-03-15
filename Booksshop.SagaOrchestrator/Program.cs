using Bookshop.SagaOrchestrator.Application.Services;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

var redisConfig = builder.Configuration.GetSection("Redis");
var redis = ConnectionMultiplexer.Connect($"{redisConfig["Host"]}:{redisConfig["Port"]}");
builder.Services.AddSingleton<IConnectionMultiplexer>(redis);
builder.Services.AddScoped<RedisService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
