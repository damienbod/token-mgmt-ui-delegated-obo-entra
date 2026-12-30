var builder = DistributedApplication.CreateBuilder(args);

var entraInstance = builder.AddParameter("web-api-entraid-instance");
var entraDomain = builder.AddParameter("web-api-entraid-domain");
var entraTenantId = builder.AddParameter("web-api-entraid-tenant-id");
var entraClientId = builder.AddParameter("web-api-entraid-client-id");

var oboEntraInstance = builder.AddParameter("web-api-entraidobo-instance");
var oboEntraDomain = builder.AddParameter("web-api-entraidobo-domain");
var oboEntraTenantId = builder.AddParameter("web-api-entraidobo-tenant-id");
var oboEntraClientId = builder.AddParameter("web-api-entraidobo-client-id");
var oboEntraClientSecret = builder.AddParameterFromConfiguration(
    "WebApiEntraIdOboEntraIDClientSecret",
    "Parameter:WebApiEntraIdOboEntraIDClientSecret",
    secret: true);
var oboScope = builder.AddParameter("web-api-entraidobo-scope-for-access-token");
var oboApiBaseAddress = builder.AddParameter("web-api-entraidobo-api-base-address");

var razorEntraInstance = builder.AddParameter("razor-page-entraid-instance");
var razorEntraDomain = builder.AddParameter("razor-page-entraid-domain");
var razorEntraTenantId = builder.AddParameter("razor-page-entraid-tenant-id");
var razorEntraClientId = builder.AddParameter("razor-page-entraid-client-id");
var razorEntraClientSecret = builder.AddParameterFromConfiguration(
    "RazorPageEntraIdEntraIdClientSecret",
    "Parameter:RazorPageEntraIdEntraIdClientSecret",
    secret: true);
var razorCallbackPath = builder.AddParameter("razor-page-entraid-callback-path");
var razorSignedOutCallbackPath = builder.AddParameter("razor-page-entraid-signed-out-callback-path");
var razorApiScope = builder.AddParameter("razor-page-entraid-api-scope-for-access-token");
var razorApiBaseAddress = builder.AddParameter("razor-page-entraid-api-base-address");

var webApiEntraId = builder.AddDotnetProject("web-api-entraid", "../WebApiEntraId/WebApiEntraId.csproj")
    .WithEnvironment("EntraID__Instance", entraInstance)
    .WithEnvironment("EntraID__Domain", entraDomain)
    .WithEnvironment("EntraID__TenantId", entraTenantId)
    .WithEnvironment("EntraID__ClientId", entraClientId)
    .WithExternalHttpEndpoints();

var webApiEntraIdObo = builder.AddDotnetProject("web-api-entraidobo", "../WebApiEntraIdObo/WebApiEntraIdObo.csproj")
    .WithEnvironment("EntraID__Instance", oboEntraInstance)
    .WithEnvironment("EntraID__Domain", oboEntraDomain)
    .WithEnvironment("EntraID__TenantId", oboEntraTenantId)
    .WithEnvironment("EntraID__ClientId", oboEntraClientId)
    .WithEnvironment("EntraID__ClientSecret", oboEntraClientSecret)
    .WithEnvironment("WebApiEntraIdObo__ScopeForAccessToken", oboScope)
    .WithEnvironment("WebApiEntraIdObo__ApiBaseAddress", oboApiBaseAddress)
    .WithReference(webApiEntraId)
    .WaitFor(webApiEntraId)
    .WithExternalHttpEndpoints();

builder.AddDotnetProject("razor-page-entraid", "../RazorPageEntraId/RazorPageEntraId.csproj")
    .WithEnvironment("EntraID__Instance", razorEntraInstance)
    .WithEnvironment("EntraID__Domain", razorEntraDomain)
    .WithEnvironment("EntraID__TenantId", razorEntraTenantId)
    .WithEnvironment("EntraID__ClientId", razorEntraClientId)
    .WithEnvironment("EntraID__ClientSecret", razorEntraClientSecret)
    .WithEnvironment("EntraID__CallbackPath", razorCallbackPath)
    .WithEnvironment("EntraID__SignedOutCallbackPath", razorSignedOutCallbackPath)
    .WithEnvironment("WebApiEntraID__ScopeForAccessToken", razorApiScope)
    .WithEnvironment("WebApiEntraID__ApiBaseAddress", razorApiBaseAddress)
    .WithReference(webApiEntraId)
    .WithReference(webApiEntraIdObo)
    .WaitFor(webApiEntraId)
    .WaitFor(webApiEntraIdObo)
    .WithExternalHttpEndpoints();

builder.Build().Run();
