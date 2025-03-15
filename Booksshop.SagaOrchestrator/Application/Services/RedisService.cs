using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;
using System.Collections.Concurrent;

namespace Bookshop.SagaOrchestrator.Application.Services
{
    public class RedisService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _database;
        private readonly ISubscriber _subscriber;
        private readonly ConcurrentDictionary<string, TaskCompletionSource<JsonElement>> _pendingResponses;
        private readonly HashSet<string> _subscribedChannels;
        private readonly ILogger<RedisService> _logger;

        public RedisService(IConnectionMultiplexer redis, ILogger<RedisService> logger)
        {
            _redis = redis;
            _database = redis.GetDatabase();
            _subscriber = redis.GetSubscriber();
            _pendingResponses = new ConcurrentDictionary<string, TaskCompletionSource<JsonElement>>();
            _subscribedChannels = new HashSet<string>();
            _logger = logger;
        }

        public async Task SetStateAsync(string key, string value)
        {
            _logger.LogInformation("Guardando estado de la saga: {Key} -> {Value}", key, value);
            await _database.StringSetAsync(key, value);
        }

        public async Task<string?> GetStateAsync(string key)
        {
            var state = await _database.StringGetAsync(key);
            _logger.LogInformation("Obtenido estado de la saga: {Key} -> {State}", key, state);
            return state;
        }

        public async Task PublishEventAsync(string channel, object message)
        {
            var jsonMessage = JsonSerializer.Serialize(message);
            _logger.LogInformation("Publicando evento en canal {Channel}: {Message}", channel, jsonMessage);
            await _subscriber.PublishAsync(channel, jsonMessage);
        }

        public async Task<JsonElement?> WaitForEventAsync(string channel, int timeoutSeconds = 25)
        {
            var tcs = new TaskCompletionSource<JsonElement>();

            lock (_subscribedChannels)
            {
                if (!_subscribedChannels.Contains(channel))
                {
                    _logger.LogInformation("Suscribiéndose al canal: {Channel}", channel);
                    _subscriber.Subscribe(channel, (ch, value) =>
                    {
                        _logger.LogInformation("Mensaje recibido en canal {Channel}: {Value}", ch, value);
                        try
                        {
                            var json = JsonSerializer.Deserialize<JsonElement>(value);
                            if (_pendingResponses.TryRemove(channel, out var pendingTcs))
                            {
                                pendingTcs.TrySetResult(json);
                                _logger.LogInformation("Tarea completada para canal: {Channel}", channel);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error al deserializar mensaje en canal: {Channel}", channel);
                            if (_pendingResponses.TryRemove(channel, out var pendingTcs))
                            {
                                pendingTcs.TrySetResult(default);
                            }
                        }
                    });
                    _subscribedChannels.Add(channel);
                }
            }

            _pendingResponses[channel] = tcs;

            _logger.LogInformation("Esperando evento en canal {Channel} con timeout de {Timeout} segundos", channel, timeoutSeconds);
            var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(timeoutSeconds)));

            if (completedTask == tcs.Task)
            {
                _logger.LogInformation("Evento recibido en canal {Channel}", channel);
                return await tcs.Task;
            }
            else
            {
                _logger.LogWarning("Timeout al esperar evento en canal {Channel}", channel);
                return null;
            }
        }
    }
}
