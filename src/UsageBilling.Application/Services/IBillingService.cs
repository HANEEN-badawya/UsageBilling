namespace UsageBilling.Application.Services;

public interface IBillingService
{
    Task<string> CreateCheckoutSessionAsync(Guid tenantId);
}
