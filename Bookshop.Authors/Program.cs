using Authors.Domain.Interfaces;
using Authors.Infrastructure.Persistence;
using Bookshop.Authors.Application.Handlers.Commands;
using Bookshop.Authors.Application.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using StackExchange.Redis;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Configurar DbContext con SQL Server (o el proveedor que uses)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQL")));


builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateAuthorSagaCommandHandler).Assembly));

// Configura Redis
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")));
builder.Services.AddHostedService<RedisSubscriberService>();

// Registra el servicio SagaService
builder.Services.AddScoped<SagaService>();
// Registrar el repositorio
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();

// Registrar MediatR (para manejar comandos y consultas)
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

// Agregar controladores
builder.Services.AddControllers();

// Agregar Swagger para documentación de la API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Habilitar Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Configurar autorización si la aplicación la requiere (JWT, Identity, etc.)
app.UseAuthorization();

app.MapControllers();

app.Run();
