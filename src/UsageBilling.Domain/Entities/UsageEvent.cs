using UsageBilling.Domain.Enums;

namespace UsageBilling.Domain.Entities;

public class UsageEvent
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public UsageType UsageType { get; set; }

    public long Quantity { get; set; }

    public string IdempotencyKey { get; set; } = string.Empty;

    public long UnitCostCents { get; set; }

    public long TotalCostCents { get; set; }

    public long InputTokens { get; set; }

    public long CachedInputTokens { get; set; }

    public long OutputTokens { get; set; }

    public long ReasoningTokens { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Tenant Tenant { get; set; } = null!;
}
