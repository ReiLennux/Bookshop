using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Bookshop.Books.Application.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Bookshop.Books.Application.Services
{
    public class RedisSubscriberService : BackgroundService
    {
        private readonly ISubscriber _subscriber;
        private readonly ILogger<RedisSubscriberService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public RedisSubscriberService(IConnectionMultiplexer redis, ILogger<RedisSubscriberService> logger, IServiceScopeFactory scopeFactory)
        {
            _subscriber = redis.GetSubscriber();
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Suscribirse al canal "bookshop.saga.create-book"
            _subscriber.Subscribe("bookshop.saga.create-book", async (channel, message) =>
            {
                _logger.LogInformation("📚 Mensaje recibido en {Channel}: {Message}", channel, message);

                try
                {
                    // Deserializar el mensaje recibido en un DTO
                    var commandDto = JsonSerializer.Deserialize<CreateBookSagaCommandDto>(message);
                    if (commandDto == null)
                    {
                        _logger.LogWarning("⚠️ No se pudo deserializar el mensaje: {Message}", message);
                        return;
                    }

                    // Validar que authorId no sea nulo o vacío
                    if (string.IsNullOrWhiteSpace(commandDto.AuthorId))
                    {
                        _logger.LogError("❌ El authorId es requerido para crear un libro.");
                        return;
                    }

                    // Crear el comando a partir del DTO
                    var command = new CreateBookSagaCommand(
                        commandDto.Title,
                        commandDto.PublishDate,
                        Guid.Parse(commandDto.AuthorId), // Convertimos el authorId a GUID
                        commandDto.SagaId
                    );

                    // Crear un scope para resolver servicios scoped
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                        var bookId = await mediator.Send(command, stoppingToken);

                        // Publicar la respuesta en el canal correspondiente
                        string responseChannel = $"bookshop.saga.book-created.{commandDto.SagaId}";
                        var response = new { bookId, commandDto.AuthorId };
                        var responseJson = JsonSerializer.Serialize(response);
                        _logger.LogInformation("✅ Publicando respuesta en {ResponseChannel}: {ResponseJson}", responseChannel, responseJson);
                        await _subscriber.PublishAsync(responseChannel, responseJson);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error procesando el mensaje en el canal {Channel}", channel);
                }
            });

            return Task.CompletedTask;
        }
    }

    public class CreateBookSagaCommandDto
    {
        public string Title { get; set; }
        public DateTime PublishDate { get; set; }
        public string AuthorId { get; set; }  // Se agrega el authorId
        public string SagaId { get; set; }
    }
}
