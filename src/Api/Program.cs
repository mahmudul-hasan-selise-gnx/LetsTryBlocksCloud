using Blocks.Genesis;

const string _serviceName = "blocks-construct-api";

await ApplicationConfigurations.ConfigureLogAndSecretsAsync(_serviceName, VaultType.Azure);
var builder = WebApplication.CreateBuilder(args);
ApplicationConfigurations.ConfigureApiEnv(builder, args);

var services = builder.Services;
services.AddHealthChecks();

ApplicationConfigurations.ConfigureServices(services, new MessageConfiguration
{
    AzureServiceBusConfiguration = new AzureServiceBusConfiguration
    {
        Queues = ["blocks_construct_listener"],
        Topics = []
    }
});

ApplicationConfigurations.ConfigureApi(services);

var app = builder.Build();

ApplicationConfigurations.ConfigureMiddleware(app);
await app.RunAsync();