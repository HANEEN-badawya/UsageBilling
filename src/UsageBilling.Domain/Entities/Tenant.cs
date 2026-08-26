namespace UsageBilling.Domain.Entities;

public class Tenant
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Subscription? Subscription { get; set; }

    public ICollection<UsageEvent> UsageEvents { get; set; }
        = new List<UsageEvent>();
}
