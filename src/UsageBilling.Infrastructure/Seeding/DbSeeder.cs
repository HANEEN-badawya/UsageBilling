using Microsoft.EntityFrameworkCore;
using UsageBilling.Domain.Entities;
using UsageBilling.Domain.Enums;
using UsageBilling.Infrastructure.Data;

namespace UsageBilling.Infrastructure.Seeding;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Plans.AnyAsync())
        {
            var freePlan = new Plan
            {
                Id = Guid.NewGuid(),
                Type = PlanType.Free,
                Name = "Free",
                MonthlyApiCallLimit = 1000,
                MonthlyAiTokenLimit = 100_000,
                ApiCallPriceCents = 0
            };

            var proPlan = new Plan
            {
                Id = Guid.NewGuid(),
                Type = PlanType.Pro,
                Name = "Pro",
                MonthlyApiCallLimit = 10_000,
                MonthlyAiTokenLimit = 1_000_000,
                ApiCallPriceCents = 1
            };

            db.Plans.AddRange(freePlan, proPlan);

            var tenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Demo Tenant"
            };

            db.Tenants.Add(tenant);

            db.Subscriptions.Add(new Subscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                PlanId = freePlan.Id,
                Status = SubscriptionStatus.Active
            });

            await db.SaveChangesAsync();
        }
    }
}
