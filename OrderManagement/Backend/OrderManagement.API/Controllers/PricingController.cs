using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.Models;
using OrderManagement.API.Services;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricingController : ControllerBase
{
    private readonly PricingEngine _pricingEngine;

    public PricingController(PricingEngine pricingEngine)
    {
        _pricingEngine = pricingEngine;
    }

    /// <summary>
    /// Calculate price for a single line item using AX 2012 trade agreement logic
    /// </summary>
    [HttpPost("calculate-line-price")]
    public async Task<ActionResult<PriceCalculationResult>> CalculateLinePrice(
        [FromBody] PriceCalculationRequest request)
    {
        try
        {
            var result = await _pricingEngine.CalculateLinePrice(
                request.CustomerId,
                request.ItemId,
                request.Quantity,
                request.UnitId,
                "EUR", // Default currency, could be from request
                DateTime.Now
            );

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Test endpoint to demonstrate AX 2012 pricing logic
    /// </summary>
    [HttpGet("demo/{customerId}/{itemId}")]
    public async Task<ActionResult> DemoPrice(string customerId, string itemId, [FromQuery] decimal quantity = 1)
    {
        try
        {
            var result = await _pricingEngine.CalculateLinePrice(
                customerId,
                itemId,
                quantity,
                "PCS",
                "EUR",
                DateTime.Now
            );

            return Ok(new
            {
                customer = customerId,
                item = itemId,
                quantity = quantity,
                basePrice = result.BasePrice,
                finalPrice = result.FinalPrice,
                lineDiscountPercent = result.LineDiscountPercent,
                lineDiscountAmount = result.LineDiscountAmount,
                savings = (result.BasePrice - result.FinalPrice) * quantity,
                calculationSteps = result.CalculationSteps
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
