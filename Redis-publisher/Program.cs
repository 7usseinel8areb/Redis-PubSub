using StackExchange.Redis;

// Open connection with Redis
ConnectionMultiplexer redis = ConnectionMultiplexer.Connect("redis");
IDatabase database = redis.GetDatabase();

while (true)
{
    Console.Write("Enter your message here: ");
    string message = Console.ReadLine();

    // The channel will the message published on
    database.Publish("channel1", message);
    Console.WriteLine("Published successfuly");
}