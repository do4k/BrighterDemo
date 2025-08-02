using System.Text.Json;
using Paramore.Brighter;

namespace BrighterDemo.Domain.Mappers;

public class OrderCreatedV1EventMessageMapper : IAmAMessageMapper<OrderCreatedV1Event>
{
    public Message MapToMessage(OrderCreatedV1Event request)
    {
        Console.WriteLine("OrderCreatedV1EventMessageMapper.MapToMessage called");
        var header = new MessageHeader(
            request.Id,
            Constants.Kafka.OrderCreatedV1EventTopicName,
            MessageType.MT_EVENT
        );
        var body = new MessageBody(JsonSerializer.Serialize(request));
        return new Message(header, body);
    }

    public OrderCreatedV1Event MapToRequest(Message message)
    {
        return JsonSerializer.Deserialize<OrderCreatedV1Event>(message.Body.Value)!;
    }
}

