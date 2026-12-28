var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("postgres")
    .WithDataVolume("enchufe-postgres")
    .AddDatabase("enchufedb");

var api = builder.AddDotnetProject("api", "../Enchufe.Api/Enchufe.Api.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(db)
    .WaitFor(db);

builder.AddDotnetProject("web", "../Enchufe.Web/Enchufe.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
