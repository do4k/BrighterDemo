using System.Diagnostics;
using Paramore.Brighter;

namespace BrighterDemo.Domain;

public class OrderCreatedV1Event : IEvent
{
    public Guid Id { get; set; }
    public Activity? Span { get; set; }
    
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid RestaurantId { get; set; }
    public DateTime Created { get; set; }
    public decimal OrderTotal { get; set; }
}