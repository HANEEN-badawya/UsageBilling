using Microsoft.EntityFrameworkCore;
using UsageBilling.Application.DTOs;
using UsageBilling.Application.Services;
using UsageBilling.Domain.Entities;
using UsageBilling.Domain.Enums;
using UsageBilling.Infrastructure.Data;

namespace UsageBilling.Infrastructure;

public class MeteringService : IMeteringService
{
    private readonly ApplicationDbContext _db;

    public MeteringService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<UsageResponse> RecordUsageAsync(
        Guid tenantId,
        RecordUsageRequest request,
        string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("Idempotency-Key is required.");

        if (request.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var existing = await _db.UsageEvents
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.IdempotencyKey == idempotencyKey);

        if (existing != null)
        {
            var existingLimit = await GetLimitAsync(
                tenantId,
                existing.UsageType);

            var existingUsed = await GetCurrentUsageAsync(
                tenantId,
                existing.UsageType);

            return new UsageResponse
            {
                UsageEventId = existing.Id,
                AlreadyProcessed = true,
                Quantity = existing.Quantity,
                TotalCostCents = existing.TotalCostCents,
                Used = existingUsed,
                Limit = existingLimit
            };
        }

        var subscription = await _db.Subscriptions
            .Include(x => x.Plan)
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.Status == SubscriptionStatus.Active);

        if (subscription == null)
            throw new InvalidOperationException(
                "Tenant does not have an active subscription.");

        var currentUsage = await GetCurrentUsageAsync(
            tenantId,
            request.UsageType);

        var limit = request.UsageType == UsageType.ApiCall
            ? subscription.Plan.MonthlyApiCallLimit
            : subscription.Plan.MonthlyAiTokenLimit;

        if (currentUsage + request.Quantity > limit)
        {
            throw new QuotaExceededException(
                $"Quota exceeded. Current usage: {currentUsage}, " +
                $"requested: {request.Quantity}, limit: {limit}.");
        }

        var unitCost = CalculateUnitCost(
            subscription.Plan,
            request.UsageType);

        var totalCost = checked(unitCost * request.Quantity);

        var usageEvent = new UsageEvent
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            UsageType = request.UsageType,
            Quantity = request.Quantity,
            IdempotencyKey = idempotencyKey,
            UnitCostCents = unitCost,
            TotalCostCents = totalCost
        };

        _db.UsageEvents.Add(usageEvent);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            var duplicate = await _db.UsageEvents
                .FirstOrDefaultAsync(x =>
                    x.TenantId == tenantId &&
                    x.IdempotencyKey == idempotencyKey);

            if (duplicate == null)
                throw;

            return new UsageResponse
            {
                UsageEventId = duplicate.Id,
                AlreadyProcessed = true,
                Quantity = duplicate.Quantity,
                TotalCostCents = duplicate.TotalCostCents,
                Used = currentUsage,
                Limit = limit
            };
        }

        return new UsageResponse
        {
            UsageEventId = usageEvent.Id,
            AlreadyProcessed = false,
            Quantity = usageEvent.Quantity,
            TotalCostCents = usageEvent.TotalCostCents,
            Used = currentUsage + request.Quantity,
            Limit = limit
        };
    }

    private async Task<long> GetCurrentUsageAsync(
        Guid tenantId,
        UsageType type)
    {
        return await _db.UsageEvents
            .Where(x =>
                x.TenantId == tenantId &&
                x.UsageType == type &&
                x.CreatedAt >= StartOfCurrentMonth())
            .SumAsync(x => (long?)x.Quantity) ?? 0;
    }

    private async Task<long> GetLimitAsync(
        Guid tenantId,
        UsageType type)
    {
        var plan = await _db.Subscriptions
            .Where(x =>
                x.TenantId == tenantId &&
                x.Status == SubscriptionStatus.Active)
            .Select(x => x.Plan)
            .FirstAsync();

        return type == UsageType.ApiCall
            ? plan.MonthlyApiCallLimit
            : plan.MonthlyAiTokenLimit;
    }

    private static long CalculateUnitCost(
        Plan plan,
        UsageType type)
    {
        return type switch
        {
            UsageType.ApiCall => plan.ApiCallPriceCents,

            // Simplified simulated AI token pricing.
            // 1 cent per 1,000 tokens.
            UsageType.AiTokens => 1,

            _ => throw new ArgumentOutOfRangeException()
        };
    }

    private static DateTime StartOfCurrentMonth()
    {
        var now = DateTime.UtcNow;

        return new DateTime(
            now.Year,
            now.Month,
            1,
            0,
            0,
            0,
            DateTimeKind.Utc);
    }
}

public class QuotaExceededException : Exception
{
    public QuotaExceededException(string message)
        : base(message)
    {
    }
}
