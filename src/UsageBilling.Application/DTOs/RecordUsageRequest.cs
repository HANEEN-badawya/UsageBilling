using UsageBilling.Domain.Enums;

namespace UsageBilling.Application.DTOs;

public class RecordUsageRequest
{
    public UsageType UsageType { get; set; }

    public long Quantity { get; set; }
}
