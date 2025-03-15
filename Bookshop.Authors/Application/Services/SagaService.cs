
using StackExchange.Redis;
using System.Text.Json;

namespace Bookshop.Authors.Application.Services
{
    public class SagaService
    {
        private readonly IDatabase _redisDb;
        private readonly ISubscriber _subscriber;

        public SagaService(IConnectionMultiplexer redis)
        {
            _redisDb = redis.GetDatabase();
            _subscriber = redis.GetSubscriber();
        }

        // 🔹 Establecer el estado de la Saga
        public async Task SetSagaStateAsync(string sagaId, string state)
        {
            await _redisDb.StringSetAsync(sagaId, state);
        }

        // 🔹 Obtener el estado de la Saga
        public async Task<string?> GetSagaStateAsync(string sagaId)
        {
            return await _redisDb.StringGetAsync(sagaId);
        }

        // 🔹 Publicar un evento en Redis
        public async Task PublishEventAsync(string channel, object message)
        {
            var jsonMessage = JsonSerializer.Serialize(message);
            await _subscriber.PublishAsync(channel, jsonMessage);
        }

        // 🔹 Esperar una respuesta de otro microservicio
        public async Task<JsonElement?> WaitForEventAsync(string channel, int timeoutSeconds = 10)
        {
            var tcs = new TaskCompletionSource<JsonElement?>();
            var token = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds)).Token;

            void Handler(RedisChannel _, RedisValue message)
            {
                try
                {
                    var response = JsonSerializer.Deserialize<JsonElement>(message!);
                    tcs.TrySetResult(response);
                }
                catch
                {
                    tcs.TrySetResult(null);
                }
            }

            _subscriber.Subscribe(channel, Handler);
            token.Register(() => tcs.TrySetResult(null));

            return await tcs.Task;
        }
    }
}
