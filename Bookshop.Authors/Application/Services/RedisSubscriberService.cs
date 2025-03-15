using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Authors.Application.Commands;
using Authors.Presentation.Dtos;
using Bookshop.Authors.Application.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Bookshop.Authors.Application.Services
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
            // Suscribirse al canal "bookshop.saga.create-author"
            _subscriber.Subscribe("bookshop.saga.create-author", async (channel, message) =>
            {
                _logger.LogInformation("Mensaje recibido en {Channel}: {Message}", channel, message);

                try
                {
                    // Deserializar el mensaje recibido en un DTO
                    var commandDto = JsonSerializer.Deserialize<CreateAuthorSagaCommandDto>(message);
                    if (commandDto == null)
                    {
                        _logger.LogWarning("No se pudo deserializar el mensaje: {Message}", message);
                        return;
                    }

                    // Crear el comando a partir del DTO
                    var command = new CreateAuthorSagaCommand(
                        commandDto.Name,
                        commandDto.LastName,
                        commandDto.BirthDay,
                        commandDto.AcademicGrades,
                        commandDto.SagaId
                    );

                    // Crear un scope para resolver servicios scoped
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                        var authorId = await mediator.Send(command, stoppingToken);

                        // Preparar la respuesta y publicarla en el canal correspondiente
                        string responseChannel = $"bookshop.saga.author-created.{commandDto.SagaId}";
                        var response = new { authorId };
                        var responseJson = JsonSerializer.Serialize(response);
                        _logger.LogInformation("Publicando respuesta en {ResponseChannel}: {ResponseJson}", responseChannel, responseJson);
                        await _subscriber.PublishAsync(responseChannel, responseJson);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error procesando el mensaje en el canal {Channel}", channel);
                }
            });
            // 🛠 Suscribirse al rollback del autor
            _subscriber.Subscribe("bookshop.saga.rollback-author", async (channel, message) =>
            {
                _logger.LogWarning("Mensaje de rollback recibido en {Channel}: {Message}", channel, message);

                try
                {
                    var rollbackDto = JsonSerializer.Deserialize<RollbackAuthorDto>(message);
                    if (rollbackDto == null)
                    {
                        _logger.LogWarning("No se pudo deserializar el mensaje: {Message}", message);
                        return;
                    }

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                        var deleteCommand = new DeleteAuthorCommand(rollbackDto.AuthorId);
                        await mediator.Send(deleteCommand, stoppingToken);

                        // Publicar evento de confirmación de rollback
                        string responseChannel = $"bookshop.saga.author-rollback.{rollbackDto.SagaId}";
                        var response = new { rollbackDto.AuthorId };
                        var responseJson = JsonSerializer.Serialize(response);
                        _logger.LogInformation("Publicando confirmación de rollback en {ResponseChannel}: {ResponseJson}", responseChannel, responseJson);
                        await _subscriber.PublishAsync(responseChannel, responseJson);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error procesando rollback en el canal {Channel}", channel);
                }
            });
            return Task.CompletedTask;
        }
    }

    public class CreateAuthorSagaCommandDto
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDay { get; set; }
        public List<AcademicGradeDto> AcademicGrades { get; set; }
        public string SagaId { get; set; }
    }

    public class RollbackAuthorDto
    {
        public Guid AuthorId { get; set; }
        public string SagaId { get; set; }
    }



}
