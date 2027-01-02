var builder = DistributedApplication.CreateBuilder(args);

var mongodb = builder.AddMongoDB("events-db");

builder.AddDotnetProject("mongodbtestapp", "../MongoDbTestApp/MongoDbTestApp.csproj")
    .WithReference(mongodb)
    .WaitFor(mongodb)
    .WithEnvironment("ConnectionStrings__MongoDb", mongodb);

try
{
    await builder.Build().RunAsync();
}
catch(TaskCanceledException)
{
    // Ignore cancellation during shutdown
}
