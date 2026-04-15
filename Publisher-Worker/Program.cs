using Publisher_Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Producer>();

var host = builder.Build();
host.Run();
