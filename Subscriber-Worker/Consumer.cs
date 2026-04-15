using Contract;
using StackExchange.Redis;
using System.Text.Json;

namespace Subscriber_Worker
{
    public class Consumer : BackgroundService
    {
        private readonly ILogger<Consumer> _logger;
        private static readonly string _connectionString = "localhost:6379";
        private static ConnectionMultiplexer _redis = ConnectionMultiplexer.Connect(_connectionString);
        private const string _channelName = "test-channel";

        public Consumer(ILogger<Consumer> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var subscriber = _redis.GetSubscriber(_channelName);
            await subscriber.SubscribeAsync(_channelName,(channel,message) =>
            {
                var messageDeserialized = JsonSerializer.Deserialize<Message>(message); 
                _logger.LogInformation($"Recieved message: {messageDeserialized}");
                //_logger.LogInformation($"Recieved message: {channel}, {message}");
            });
        }
    }
}
