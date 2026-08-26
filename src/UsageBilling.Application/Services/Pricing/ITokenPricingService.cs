namespace UsageBilling.Application.Services.Pricing;

public interface ITokenPricingService
{
    long CalculateCostCents(
        long inputTokens,
        long cachedInputTokens,
        long outputTokens,
        long reasoningTokens);
}
