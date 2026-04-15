using StackExchange.Redis;

ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("redis");

// Here the message subscribe on channel1
var subscriber = redis.GetSubscriber();

subscriber.Subscribe("channel1", (channel, message) =>
{
    Console.WriteLine($"Message Recieved: {message}");
});

Console.ReadLine();