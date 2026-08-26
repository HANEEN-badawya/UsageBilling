using Microsoft.AspNetCore.Mvc;
using UsageBilling.Application.Services;

namespace UsageBilling.Api.Controllers;

[ApiController]
[Route("api/billing")]
public class BillingController : ControllerBase
{
    private readonly IBillingService _billingService;

    public BillingController(
        IBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        [FromHeader(Name = "X-Tenant-Id")] Guid tenantId)
    {
        var url =
            await _billingService
                .CreateCheckoutSessionAsync(tenantId);

        return Ok(new
        {
            checkoutUrl = url
        });
    }
}
