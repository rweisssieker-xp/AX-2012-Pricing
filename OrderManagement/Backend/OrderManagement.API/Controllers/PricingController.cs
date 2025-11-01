using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.Models;
using OrderManagement.API.Services;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricingController : ControllerBase
{
    private readonly PricingEngine _pricingEngine;
    private readonly PricingTraceService _traceService;
    private readonly TraceV2Service _traceV2Service;
    private readonly AgreementAnalysisService _analysisService;

    public PricingController(PricingEngine pricingEngine, PricingTraceService traceService, TraceV2Service traceV2Service, AgreementAnalysisService analysisService)
    {
        _pricingEngine = pricingEngine;
        _traceService = traceService;
        _traceV2Service = traceV2Service;
        _analysisService = analysisService;
    }

    /// <summary>
    /// What-if simulator: compares two scenarios and returns their traces
    /// </summary>
    [HttpPost("simulate")]
    public async Task<ActionResult> Simulate([FromBody] PricingSimulationRequest body)
    {
        try
        {
            var a = await _pricingEngine.CalculateLinePrice(body.A.CustomerId, body.A.ItemId, body.A.Quantity, body.A.UnitId, body.CurrencyCode ?? "EUR", body.Date ?? DateTime.Now);
            var b = await _pricingEngine.CalculateLinePrice(body.B.CustomerId, body.B.ItemId, body.B.Quantity, body.B.UnitId, body.CurrencyCode ?? "EUR", body.Date ?? DateTime.Now);
            return Ok(new
            {
                a = _traceService.BuildTrace(a),
                b = _traceService.BuildTrace(b)
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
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
    /// Returns a detailed pricing trace for explainability and debugging
    /// </summary>
    [HttpPost("trace")]
    public async Task<ActionResult> Trace([FromBody] PriceCalculationRequest request)
    {
        try
        {
            var result = await _pricingEngine.CalculateLinePrice(
                request.CustomerId,
                request.ItemId,
                request.Quantity,
                request.UnitId,
                "EUR",
                DateTime.Now
            );

            var trace = _traceService.BuildTrace(result);
            return Ok(trace);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Returns enhanced trace V2 with decision tree and top factors
    /// </summary>
    [HttpPost("trace/v2")]
    public async Task<ActionResult> TraceV2([FromBody] PriceCalculationRequest request)
    {
        try
        {
            var result = await _pricingEngine.CalculateLinePrice(
                request.CustomerId,
                request.ItemId,
                request.Quantity,
                request.UnitId,
                "EUR",
                DateTime.Now
            );

            var traceV2 = _traceV2Service.BuildTraceV2(result);
            return Ok(traceV2);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Compares two pricing scenarios and returns delta explanation
    /// </summary>
    [HttpPost("trace/v2/delta")]
    public async Task<ActionResult> TraceDelta([FromBody] PricingSimulationRequest request)
    {
        try
        {
            var resultA = await _pricingEngine.CalculateLinePrice(
                request.A.CustomerId,
                request.A.ItemId,
                request.A.Quantity,
                request.A.UnitId,
                request.CurrencyCode ?? "EUR",
                request.Date ?? DateTime.Now
            );

            var resultB = await _pricingEngine.CalculateLinePrice(
                request.B.CustomerId,
                request.B.ItemId,
                request.B.Quantity,
                request.B.UnitId,
                request.CurrencyCode ?? "EUR",
                request.Date ?? DateTime.Now
            );

            var traceBefore = _traceV2Service.BuildTraceV2(resultA);
            var traceAfter = _traceV2Service.BuildTraceV2(resultB);
            var delta = _traceV2Service.CompareTraces(traceBefore, traceAfter);
            
            return Ok(delta);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Suggest next quantity breaks (with unit price) for an item
    /// </summary>
    [HttpPost("next-breaks")]
    public async Task<ActionResult> NextBreaks([FromBody] NextBreakRequest request)
    {
        try
        {
            var list = await _pricingEngine.GetNextQuantityBreaks(
                request.CustomerId,
                request.ItemId,
                request.Quantity,
                request.UnitId,
                request.CurrencyCode,
                DateTime.Now,
                request.MaxSuggestions
            );
            return Ok(list);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Analyze pricing agreements and return overlapping/conflicting entries
    /// </summary>
    [HttpGet("analyze-conflicts")]
    public async Task<ActionResult> AnalyzeConflicts([FromQuery] RelationType? relationType)
    {
        var list = await _analysisService.FindConflicts(relationType);
        return Ok(list);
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
