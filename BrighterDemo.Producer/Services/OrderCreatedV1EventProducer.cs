using AutoFixture;
using BrighterDemo.Domain;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;
using Paramore.Brighter.MessagingGateway.Kafka;

namespace BrighterDemo.Producer.Services;

public class OrderCreatedV1EventProducer : IHostedService
{
    private Fixture _fixture;
    private readonly IAmACommandProcessor _commandProcessor;
    private readonly ILogger<OrderCreatedV1EventProducer> _logger;

    public OrderCreatedV1EventProducer(IAmACommandProcessor commandProcessor, ILogger<OrderCreatedV1EventProducer> logger)
    {
        _fixture = new Fixture();
        _commandProcessor = commandProcessor;
        _logger = logger;
    }
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        while (cancellationToken.IsCancellationRequested is false)
        {
            try
            {
                _logger.LogInformation("Producing OrderCreatedV1Event...");
                var @event = _fixture.Create<OrderCreatedV1Event>();
                await _commandProcessor.PostAsync(@event, true, cancellationToken: cancellationToken);
                _logger.LogInformation("Published OrderCreatedV1Event.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing OrderCreatedV1Event");
            }
            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}