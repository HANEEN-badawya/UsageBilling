namespace UsageBilling.Domain.Entities;

public class StripeEvent
{
    public Guid Id { get; set; }

    public string StripeEventId { get; set; } = string.Empty;

    public string EventType { get; set; } = string.Empty;

    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
