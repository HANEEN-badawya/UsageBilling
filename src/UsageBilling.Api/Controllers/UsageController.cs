using Microsoft.AspNetCore.Mvc;
using UsageBilling.Application.DTOs;
using UsageBilling.Application.Services;
using UsageBilling.Infrastructure;

namespace UsageBilling.Api.Controllers;

[ApiController]
[Route("api/usage")]
public class UsageController : ControllerBase
{
    private readonly IMeteringService _meteringService;

    public UsageController(IMeteringService meteringService)
    {
        _meteringService = meteringService;
    }

    [HttpPost]
    public async Task<IActionResult> RecordUsage(
        [FromHeader(Name = "X-Tenant-Id")] Guid tenantId,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        [FromBody] RecordUsageRequest request)
    {
        try
        {
            var result = await _meteringService.RecordUsageAsync(
                tenantId,
                request,
                idempotencyKey);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                error = ex.Message
            });
        }
        catch (QuotaExceededException ex)
        {
            return StatusCode(429, new
            {
                error = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(402, new
            {
                error = ex.Message
            });
        }
    }

[HttpGet]
public async Task<IActionResult> GetUsage(
    [FromHeader(Name = "X-Tenant-Id")] Guid tenantId,
    [FromServices] IUsageQueryService usageQueryService)
{
    try
    {
        var result = await usageQueryService.GetUsageAsync(tenantId);

        return Ok(result);
    }
    catch (InvalidOperationException ex)
    {
        return StatusCode(402, new
        {
            error = ex.Message
        });
    }
}

}
