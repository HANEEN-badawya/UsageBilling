using Microsoft.EntityFrameworkCore;
using UsageBilling.Domain.Entities;

namespace UsageBilling.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<UsageEvent> UsageEvents => Set<UsageEvent>();
    public DbSet<StripeEvent> StripeEvents => Set<StripeEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tenant>()
            .HasOne(t => t.Subscription)
            .WithOne(s => s.Tenant)
            .HasForeignKey<Subscription>(s => s.TenantId);

        modelBuilder.Entity<Subscription>()
            .HasOne(s => s.Plan)
            .WithMany(p => p.Subscriptions)
            .HasForeignKey(s => s.PlanId);

        modelBuilder.Entity<UsageEvent>()
            .HasOne(u => u.Tenant)
            .WithMany(t => t.UsageEvents)
            .HasForeignKey(u => u.TenantId);

        // Critical idempotency constraint
        modelBuilder.Entity<UsageEvent>()
            .HasIndex(u => new
            {
                u.TenantId,
                u.IdempotencyKey
            })
            .IsUnique();

        // Critical Stripe webhook deduplication constraint
        modelBuilder.Entity<StripeEvent>()
            .HasIndex(e => e.StripeEventId)
            .IsUnique();

        modelBuilder.Entity<Tenant>()
            .Property(t => t.Name)
            .HasMaxLength(200);

        modelBuilder.Entity<UsageEvent>()
            .Property(u => u.IdempotencyKey)
            .HasMaxLength(200);

        modelBuilder.Entity<StripeEvent>()
            .Property(e => e.StripeEventId)
            .HasMaxLength(200);
    }
}
