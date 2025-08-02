// See https://aka.ms/new-console-template for more information

using BrighterDemo.Domain;
using BrighterDemo.Domain.Mappers;
using BrighterDemo.Producer.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Brighter.MessagingGateway.Kafka;

var host = new HostBuilder()
    .ConfigureLogging(logging =>
    {
        logging.AddConsole();
    })
    .ConfigureServices((context, services) =>
    {
        services.AddLogging(builder => builder.AddConsole());
        services.AddBrighter(options =>
            {
                options.HandlerLifetime = ServiceLifetime.Scoped;
                options.CommandProcessorLifetime = ServiceLifetime.Scoped;
                options.MapperLifetime = ServiceLifetime.Singleton;
            })
            .UseExternalBus(
                new KafkaProducerRegistryFactory(
                    new KafkaMessagingGatewayConfiguration
                    {
                        Name = $"{Constants.Kafka.OrderCreatedV1EventTopicName}.producer",
                        BootStrapServers = [Constants.Kafka.BootstrapServers],
                        SecurityProtocol = SecurityProtocol.Plaintext,
                        Debug = "msg"
                    },
                    [
                        new KafkaPublication
                        {
                            Topic = new RoutingKey(Constants.Kafka.OrderCreatedV1EventTopicName),
                            NumPartitions = 3,
                            ReplicationFactor = 3,
                            MessageTimeoutMs = 1000,
                            RequestTimeoutMs = 1000,
                            MakeChannels = OnMissingChannel.Create,
                            BatchNumberMessages = 1,
                        }
                    ]
                ).Create())
            .AutoFromAssemblies(typeof(OrderCreatedV1EventMessageMapper).Assembly);
        services.AddHostedService<OrderCreatedV1EventProducer>();
    }).Build();

await host.RunAsync();

