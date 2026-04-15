using Contract;
using StackExchange.Redis;
using System.Text.Json;

namespace Publisher_Worker
{
    public class Producer : BackgroundService
    {
        private readonly ILogger<Producer> _logger;
        private static readonly string _connectionString = "localhost:6379";
        private static ConnectionMultiplexer _redis = ConnectionMultiplexer.Connect(_connectionString);
        private const string _channelName = "test-channel";

        public Producer(ILogger<Producer> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var subscriber = _redis.GetSubscriber();
            var count = 0;
            while (!stoppingToken.IsCancellationRequested)
            {
                var message = new Message(Guid.NewGuid(), DateTime.UtcNow);
                var messageJson = JsonSerializer.Serialize(message);

                await subscriber.PublishAsync(_channelName, messageJson);
                //await subscriber.PublishAsync(_channelName, $"Test message number{++count}");
                //await subscriber.PublishAsync(_channelName, $"Test message number{++count}", CommandFlags.****);


                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
