var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL runs in a Docker container. The data volume keeps data when the app restarts.
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var database = postgres.AddDatabase("projectbuilder");

// The API gets the database connection string and starts only after the database is ready.
var api = builder.AddDotnetProject("api", "../ProjectBuilder.Api/ProjectBuilder.Api.csproj")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health");

// The UI finds the API by name ("api") through service discovery, no hard-coded URLs.
builder.AddDotnetProject("web", "../ProjectBuilder.Web/ProjectBuilder.Web.csproj")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
