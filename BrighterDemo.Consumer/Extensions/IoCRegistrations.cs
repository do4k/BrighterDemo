using System.Runtime.InteropServices;
using BrighterDemo.Consumer.Handlers;
using BrighterDemo.Domain;
using BrighterDemo.Domain.Mappers;
using Microsoft.Extensions.DependencyInjection;
using Paramore.Brighter;
using Paramore.Brighter.Extensions.DependencyInjection;
using Paramore.Brighter.MessagingGateway.Kafka;
using Paramore.Brighter.ServiceActivator.Extensions.DependencyInjection;
using Paramore.Brighter.ServiceActivator.Extensions.Hosting;

namespace BrighterDemo.Consumer.Extensions;

public static class IoCRegistrations
{
    public static IServiceCollection ConfigureBrighter(this IServiceCollection services)
    {
        services.AddBrighter()
            .AutoFromAssemblies(typeof(OrderCreatedV1EventHandler).Assembly, typeof(OrderCreatedV1EventMessageMapper).Assembly);
        
        var subscriptions = new KafkaSubscription[]
        {
            new KafkaSubscription<OrderCreatedV1Event>(
                new SubscriptionName($"{Constants.Kafka.OrderCreatedV1EventTopicName}.subscription"),
                channelName: new ChannelName(Constants.Kafka.OrderCreatedV1EventTopicName),
                routingKey: new RoutingKey(Constants.Kafka.OrderCreatedV1EventTopicName),
                groupId: Constants.Kafka.Consumer.GroupId,
                timeoutInMilliseconds: 100,
                commitBatchSize: 5,
                sweepUncommittedOffsetsIntervalMs: 3000
            )
        };
		
        var consumerFactory = new KafkaMessageConsumerFactory(
            new KafkaMessagingGatewayConfiguration
            {
                Name = Constants.Kafka.OrderCreatedV1EventTopicName,
                BootStrapServers = [Constants.Kafka.BootstrapServers],
                SecurityProtocol = SecurityProtocol.Plaintext
            }
        );

        services.AddServiceActivator(options =>
        {
            options.Subscriptions = subscriptions;
            options.ChannelFactory = new ChannelFactory(consumerFactory);
        }).AutoFromAssemblies();


        services.AddHostedService<ServiceActivatorHostedService>();

        return services;
    }
}