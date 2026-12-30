var builder = DistributedApplication.CreateBuilder(args);

var entraInstance = builder.AddParameter("web-api-entraid-instance");
var entraDomain = builder.AddParameter("web-api-entraid-domain");
var entraTenantId = builder.AddParameter("web-api-entraid-tenant-id");
var entraClientId = builder.AddParameter("web-api-entraid-client-id");

var webApiEntraId = builder.AddDotnetProject("web-api-entraid", "../WebApiEntraId/WebApiEntraId.csproj")
    .WithEnvironment("EntraID__Instance", entraInstance)
    .WithEnvironment("EntraID__Domain", entraDomain)
    .WithEnvironment("EntraID__TenantId", entraTenantId)
    .WithEnvironment("EntraID__ClientId", entraClientId)
    .WithExternalHttpEndpoints();

var webApiEntraIdObo = builder.AddDotnetProject("web-api-entraidobo", "../WebApiEntraIdObo/WebApiEntraIdObo.csproj")
    .WithReference(webApiEntraId)
    .WaitFor(webApiEntraId)
    .WithExternalHttpEndpoints();

builder.AddDotnetProject("razor-page-entraid", "../RazorPageEntraId/RazorPageEntraId.csproj")
    .WithReference(webApiEntraId)
    .WithReference(webApiEntraIdObo)
    .WaitFor(webApiEntraId)
    .WaitFor(webApiEntraIdObo)
    .WithExternalHttpEndpoints();

builder.Build().Run();
