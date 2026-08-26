namespace UsageBilling.Application.DTOs;

public class UsageResponse
{
    public Guid UsageEventId { get; set; }

    public bool AlreadyProcessed { get; set; }

    public long Quantity { get; set; }

    public long TotalCostCents { get; set; }

    public long Used { get; set; }

    public long Limit { get; set; }
}
