using Blocks.Genesis;


const string _serviceName = "blocks-construct-worker";

await ApplicationConfigurations.ConfigureLogAndSecretsAsync(_serviceName, VaultType.Azure);

await CreateHostBuilder(args).Build().RunAsync();

IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)

        .ConfigureAppConfiguration((context, builder) =>
        {
            ApplicationConfigurations.ConfigureWorkerEnv(builder, args);
        })

        .ConfigureServices((services) =>
        {
            services.AddHttpClient();

            ApplicationConfigurations.ConfigureWorker(services, new MessageConfiguration
            {
                AzureServiceBusConfiguration = new AzureServiceBusConfiguration
                {
                    Queues = ["blocks_construct_listener"],
                    Topics = []
                }
            });
        });