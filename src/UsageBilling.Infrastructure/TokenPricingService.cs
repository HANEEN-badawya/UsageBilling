using UsageBilling.Application.Services.Pricing;

namespace UsageBilling.Infrastructure;

public class TokenPricingService : ITokenPricingService
{
    // Prices per 1,000 tokens.
    private const long InputPriceCentsPer1K = 1;
    private const long CachedInputPriceCentsPer1K = 1;
    private const long OutputPriceCentsPer1K = 3;

    public long CalculateCostCents(
        long inputTokens,
        long cachedInputTokens,
        long outputTokens,
        long reasoningTokens)
    {
        if (inputTokens < 0 ||
            cachedInputTokens < 0 ||
            outputTokens < 0 ||
            reasoningTokens < 0)
        {
            throw new ArgumentException(
                "Token counts cannot be negative.");
        }

        if (cachedInputTokens > inputTokens)
        {
            throw new ArgumentException(
                "Cached input tokens cannot exceed input tokens.");
        }

        var uncachedInputTokens =
            inputTokens - cachedInputTokens;

        var billableOutputTokens =
            outputTokens + reasoningTokens;

        var inputCost =
            Calculate(uncachedInputTokens, InputPriceCentsPer1K);

        var cachedCost =
            Calculate(
                cachedInputTokens,
                CachedInputPriceCentsPer1K);

        var outputCost =
            Calculate(
                billableOutputTokens,
                OutputPriceCentsPer1K);

        return checked(
            inputCost +
            cachedCost +
            outputCost);
    }

    private static long Calculate(
        long tokens,
        long pricePer1K)
    {
        return checked(
            (tokens * pricePer1K) / 1000);
    }
}
