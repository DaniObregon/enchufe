var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddDotnetProject("api", "../Enchufe.Api/Enchufe.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("web", "../Enchufe.Web/Enchufe.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
