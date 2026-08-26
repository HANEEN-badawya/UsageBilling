using Microsoft.EntityFrameworkCore;
using UsageBilling.Application.Services;
using UsageBilling.Domain.Enums;
using UsageBilling.Infrastructure.Data;

namespace UsageBilling.Infrastructure;

public class UsageQueryService : IUsageQueryService
{
    private readonly ApplicationDbContext _db;

    public UsageQueryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<object> GetUsageAsync(Guid tenantId)
    {
        var subscription = await _db.Subscriptions
            .Include(x => x.Plan)
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.Status == SubscriptionStatus.Active);

        if (subscription == null)
            throw new InvalidOperationException(
                "Tenant does not have an active subscription.");

        var start = new DateTime(
            DateTime.UtcNow.Year,
            DateTime.UtcNow.Month,
            1,
            0, 0, 0,
            DateTimeKind.Utc);

        var usage = await _db.UsageEvents
            .Where(x =>
                x.TenantId == tenantId &&
                x.CreatedAt >= start)
            .GroupBy(x => x.UsageType)
            .Select(g => new
            {
                Type = g.Key,
                Used = g.Sum(x => x.Quantity),
                CostCents = g.Sum(x => x.TotalCostCents)
            })
            .ToListAsync();

        var api = usage.FirstOrDefault(x =>
            x.Type == UsageType.ApiCall);

        var ai = usage.FirstOrDefault(x =>
            x.Type == UsageType.AiTokens);

        return new
        {
            plan = subscription.Plan.Name,

            apiCalls = new
            {
                used = api?.Used ?? 0,
                limit = subscription.Plan.MonthlyApiCallLimit,
                costCents = api?.CostCents ?? 0
            },

            aiTokens = new
            {
                used = ai?.Used ?? 0,
                limit = subscription.Plan.MonthlyAiTokenLimit,
                costCents = ai?.CostCents ?? 0
            },

            totalCostCents =
                (api?.CostCents ?? 0) +
                (ai?.CostCents ?? 0)
        };
    }
}
