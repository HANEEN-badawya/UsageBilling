namespace UsageBilling.Application.Services;

public interface IUsageQueryService
{
    Task<object> GetUsageAsync(Guid tenantId);
}
