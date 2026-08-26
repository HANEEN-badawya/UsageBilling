using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe.Checkout;
using UsageBilling.Application.Services;
using UsageBilling.Infrastructure.Data;

namespace UsageBilling.Infrastructure;

public class BillingService : IBillingService
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _configuration;

    public BillingService(
        ApplicationDbContext db,
        IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<string> CreateCheckoutSessionAsync(
        Guid tenantId)
    {
        var tenant = await _db.Tenants
            .FirstOrDefaultAsync(x => x.Id == tenantId);

        if (tenant == null)
            throw new InvalidOperationException(
                "Tenant not found.");

        var priceId =
            _configuration["Stripe:ProPriceId"];

        if (string.IsNullOrWhiteSpace(priceId))
            throw new InvalidOperationException(
                "Stripe Pro Price ID is not configured.");

        var options = new SessionCreateOptions
        {
            Mode = "subscription",

            LineItems = new List<SessionLineItemOptions>
            {
                new()
                {
                    Price = priceId,
                    Quantity = 1
                }
            },

            SuccessUrl =
                "http://localhost:5230/billing/success",

            CancelUrl =
                "http://localhost:5230/billing/cancel",

            Metadata = new Dictionary<string, string>
            {
                ["tenantId"] = tenantId.ToString()
            }
        };

        var secretKey = "Stripe:SecretKey";

if (string.IsNullOrWhiteSpace(secretKey))
    throw new InvalidOperationException(
        "Stripe Secret Key is not configured.");
Console.WriteLine($"STRIPE KEY USED: {secretKey}");
Stripe.StripeConfiguration.ApiKey = secretKey;

var service = new SessionService();

var session =
    await service.CreateAsync(options);

        return session.Url;
    }
}
