using UsageBilling.Infrastructure;
using Xunit;

namespace UsageBilling.Tests.Pricing;

public class TokenPricingTests
{
    private readonly TokenPricingService _service = new();

    [Fact]
    public void OutputTokens_ArePricedCorrectly()
    {
        var result = _service.CalculateCostCents(
            inputTokens: 0,
            cachedInputTokens: 0,
            outputTokens: 1000,
            reasoningTokens: 0);

        Assert.Equal(3, result);
    }

    [Fact]
    public void ReasoningTokens_CountAsOutput()
    {
        var result = _service.CalculateCostCents(
            inputTokens: 0,
            cachedInputTokens: 0,
            outputTokens: 1000,
            reasoningTokens: 1000);

        Assert.Equal(6, result);
    }

    [Fact]
    public void CachedInput_IsPricedSeparately()
    {
        var result = _service.CalculateCostCents(
            inputTokens: 2000,
            cachedInputTokens: 1000,
            outputTokens: 0,
            reasoningTokens: 0);

        Assert.Equal(2, result);
    }

    [Fact]
    public void CachedInput_CannotExceedInput()
    {
        Assert.Throws<ArgumentException>(() =>
            _service.CalculateCostCents(
                100,
                200,
                0,
                0));
    }
}
