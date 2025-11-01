using OrderManagement.API.Services;

namespace OrderManagement.API.Services;

public class PricingTraceService
{
    public PricingTrace BuildTrace(PriceCalculationResult result)
    {
        return new PricingTrace
        {
            Steps = result.CalculationSteps,
            BasePrice = result.BasePrice,
            FinalPrice = result.FinalPrice,
            AppliedPriceAgreementId = result.AppliedPriceAgreementId,
            AppliedLineDiscAgreementId = result.AppliedLineDiscAgreementId,
            LineDiscountPercent = result.LineDiscountPercent,
            LineDiscountAmount = result.LineDiscountAmount
        };
    }
}

public class PricingTrace
{
    public List<string> Steps { get; set; } = new();
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }
    public decimal LineDiscountPercent { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public string? AppliedPriceAgreementId { get; set; }
    public string? AppliedLineDiscAgreementId { get; set; }
}


