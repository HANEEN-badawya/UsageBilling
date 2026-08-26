using UsageBilling.Application.DTOs;

namespace UsageBilling.Application.Services;

public interface IMeteringService
{
    Task<UsageResponse> RecordUsageAsync(
        Guid tenantId,
        RecordUsageRequest request,
        string idempotencyKey);
}
