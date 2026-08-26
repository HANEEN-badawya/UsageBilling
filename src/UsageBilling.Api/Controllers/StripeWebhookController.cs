using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using UsageBilling.Domain.Entities;
using UsageBilling.Domain.Enums;
using UsageBilling.Infrastructure.Data;

namespace UsageBilling.Api.Controllers;

[ApiController]
[Route("api/webhooks/stripe")]
public class StripeWebhookController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _configuration;

    public StripeWebhookController(
        ApplicationDbContext db,
        IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> Handle()
    {
       
Console.WriteLine("STRIPE WEBHOOK RECEIVED");
 using var reader =
            new StreamReader(Request.Body);

        var json = await reader.ReadToEndAsync();

        var signature =
            Request.Headers["Stripe-Signature"].ToString();

        var webhookSecret =
            _configuration["Stripe:WebhookSecret"];

        if (string.IsNullOrWhiteSpace(webhookSecret))
            return BadRequest("Webhook secret is not configured.");

        Event stripeEvent;

        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                json,
                signature,
                webhookSecret);
        }
        catch (Exception ex)
{
    Console.WriteLine($"STRIPE WEBHOOK ERROR: {ex.Message}");
    return BadRequest("Invalid Stripe signature.");
}
        var alreadyProcessed =
            await _db.StripeEvents
                .AnyAsync(x =>
                    x.StripeEventId == stripeEvent.Id);

        if (alreadyProcessed)
        {
            return Ok(new
            {
                message = "Event already processed."
            });
        }

        switch (stripeEvent.Type)
        {
            case "checkout.session.completed":

                var checkoutSession =
                    stripeEvent.Data.Object
                    as Session;

                if (checkoutSession?.Metadata == null ||
    !checkoutSession.Metadata.TryGetValue(
        "tenantId",
        out var tenantIdValue) ||
    !Guid.TryParse(
        tenantIdValue,
        out var tenantId))
{
    Console.WriteLine("STRIPE ERROR: Tenant ID missing from checkout session.");
    return BadRequest(
        "Tenant ID missing from checkout session.");
}

                var tenant =
                    await _db.Tenants
                        .FirstOrDefaultAsync(
                            x => x.Id == tenantId);

                if (tenant == null)
                    return BadRequest("Tenant not found.");

                var proPlan =
                    await _db.Plans
                        .FirstOrDefaultAsync(
                            x => x.Type == PlanType.Pro);

                if (proPlan == null)
                    return BadRequest("Pro plan not found.");

                var subscription =
                    await _db.Subscriptions
                        .FirstOrDefaultAsync(
                            x => x.TenantId == tenantId);

                if (subscription == null)
                {
                    subscription = new UsageBilling.Domain.Entities.Subscription
                    {
                        Id = Guid.NewGuid(),
                        TenantId = tenantId,
                        PlanId = proPlan.Id,
                        Status = SubscriptionStatus.Active,
                        StripeCustomerId =
                            checkoutSession.CustomerId,
                        StripeSubscriptionId =
                            checkoutSession.SubscriptionId
                    };

                    _db.Subscriptions.Add(subscription);
                }
                else
                {
                    subscription.PlanId = proPlan.Id;
                    subscription.Status =
                        SubscriptionStatus.Active;

                    subscription.StripeCustomerId =
                        checkoutSession.CustomerId;

                    subscription.StripeSubscriptionId =
                        checkoutSession.SubscriptionId;
                }

                break;

            case "customer.subscription.updated":

                var updatedSubscription =
                    stripeEvent.Data.Object
                    as Stripe.Subscription;

                if (updatedSubscription != null)
                {
                    var localSubscription =
                        await _db.Subscriptions
                            .FirstOrDefaultAsync(
                                x =>
                                    x.StripeSubscriptionId ==
                                    updatedSubscription.Id);

                    if (localSubscription != null)
                    {
                        localSubscription.Status =
                            MapStatus(
                                updatedSubscription.Status);
                    }
                }

                break;

            case "customer.subscription.deleted":

                var deletedSubscription =
                    stripeEvent.Data.Object
                    as Stripe.Subscription;

                if (deletedSubscription != null)
                {
                    var localSubscription =
                        await _db.Subscriptions
                            .FirstOrDefaultAsync(
                                x =>
                                    x.StripeSubscriptionId ==
                                    deletedSubscription.Id);

                    if (localSubscription != null)
                    {
                        var freePlan =
                            await _db.Plans
                                .FirstOrDefaultAsync(
                                    x =>
                                        x.Type ==
                                        PlanType.Free);

                        if (freePlan != null)
                            localSubscription.PlanId =
                                freePlan.Id;

                        localSubscription.Status =
                            SubscriptionStatus.Canceled;
                    }
                }

                break;
        }

        _db.StripeEvents.Add(
            new StripeEvent
            {
                Id = Guid.NewGuid(),
                StripeEventId = stripeEvent.Id,
                EventType = stripeEvent.Type,
                ProcessedAt = DateTime.UtcNow
            });

        await _db.SaveChangesAsync();

        return Ok(new
        {
            received = true
        });
    }

    private static SubscriptionStatus MapStatus(
        string status)
    {
        return status switch
        {
            "active" =>
                SubscriptionStatus.Active,

            "canceled" =>
                SubscriptionStatus.Canceled,

            "past_due" =>
                SubscriptionStatus.PastDue,

            _ =>
                SubscriptionStatus.Incomplete
        };
    }
}
