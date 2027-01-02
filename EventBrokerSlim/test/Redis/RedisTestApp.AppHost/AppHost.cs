var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("events-db"); // .WithRedisInsight();

builder.AddDotnetProject("redistestapp", "../RedisTestApp/RedisTestApp.csproj")
    .WithReference(redis)
    .WaitFor(redis)
    .WithEnvironment("ConnectionStrings__Redis", redis);

try
{
    await builder.Build().RunAsync();
}
catch(TaskCanceledException)
{
    // Ignore cancellation during shutdown
}
