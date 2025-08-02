using System.Text.Json;
using BrighterDemo.Domain;
using Microsoft.Extensions.Logging;
using Paramore.Brighter;

namespace BrighterDemo.Consumer.Handlers;

public class OrderCreatedV1EventHandler : RequestHandler<OrderCreatedV1Event>
{
    private readonly ILogger<OrderCreatedV1EventHandler> _logger;

    public OrderCreatedV1EventHandler(ILogger<OrderCreatedV1EventHandler> logger)
    {
        _logger = logger;
    }
    
    public override OrderCreatedV1Event Handle(OrderCreatedV1Event command)
    {
        _logger.LogInformation(JsonSerializer.Serialize(command));
        return base.Handle(command);
    }
}