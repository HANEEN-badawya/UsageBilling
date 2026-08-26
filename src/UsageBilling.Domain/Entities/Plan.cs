using UsageBilling.Domain.Enums;

namespace UsageBilling.Domain.Entities;

public class Plan
{
    public Guid Id { get; set; }

    public PlanType Type { get; set; }

    public string Name { get; set; } = string.Empty;

    public long MonthlyApiCallLimit { get; set; }

    public long MonthlyAiTokenLimit { get; set; }

    public long ApiCallPriceCents { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Subscription> Subscriptions { get; set; }
        = new List<Subscription>();
}
