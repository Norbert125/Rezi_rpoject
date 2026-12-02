var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL in a Docker container; the data volume keeps the data between runs.
var db = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("rezidb");

// The API gets the connection string of "rezidb" and starts only when the database is ready.
builder.AddDotnetProject("api", "../Rezi.Api/Rezi.Api.csproj")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
