using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.Models;
using OrderManagement.API.Services;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecommendationsController : ControllerBase
{
    private readonly RecommendationsService _service;

    public RecommendationsController(RecommendationsService service)
    {
        _service = service;
    }

    public class RecRequest
    {
        public string CustomerId { get; set; } = "";
        public string ItemId { get; set; } = "";
        public decimal Quantity { get; set; }
        public string UnitId { get; set; } = "";
        public string CurrencyCode { get; set; } = "EUR";
    }

    [HttpPost]
    public async Task<ActionResult> Get([FromBody] RecRequest request)
    {
        var list = await _service.GetRecommendations(request.CustomerId, request.ItemId, request.Quantity, request.UnitId, request.CurrencyCode, DateTime.Now);
        return Ok(list);
    }
}


