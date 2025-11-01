using OrderManagement.API.Models;

namespace OrderManagement.API.Services;

public class TraceV2Service
{
    public PricingTraceV2 BuildTraceV2(PriceCalculationResult result)
    {
        var steps = result.CalculationSteps ?? new List<string>();
        var tree = BuildDecisionTree(steps);
        var topFactors = ExtractTopFactors(steps, result);
        
        return new PricingTraceV2
        {
            BasePrice = result.BasePrice,
            FinalPrice = result.FinalPrice,
            LineDiscountPercent = result.LineDiscountPercent,
            LineDiscountAmount = result.LineDiscountAmount,
            AppliedPriceAgreementId = result.AppliedPriceAgreementId,
            AppliedLineDiscAgreementId = result.AppliedLineDiscAgreementId,
            DecisionTree = tree,
            TopFactors = topFactors,
            Steps = steps // Keep backward compatibility
        };
    }

    public PricingTraceDelta CompareTraces(PricingTraceV2 before, PricingTraceV2 after)
    {
        var delta = new PricingTraceDelta
        {
            PriceDelta = after.FinalPrice - before.FinalPrice,
            PriceDeltaPercent = before.FinalPrice != 0 ? (after.FinalPrice - before.FinalPrice) / before.FinalPrice * 100m : 0m,
            DiscountDelta = after.LineDiscountPercent - before.LineDiscountPercent,
            Before = before,
            After = after,
            Explanations = BuildDeltaExplanations(before, after)
        };

        return delta;
    }

    private TraceNode BuildDecisionTree(List<string> steps)
    {
        var root = new TraceNode { Type = "root", Label = "Price Calculation", Value = "" };
        var currentNode = root;

        foreach (var step in steps)
        {
            var node = ParseStepToNode(step);
            if (node != null)
            {
                currentNode.Children.Add(node);
                // Set parent for drill-down
                node.Parent = currentNode;
                // Update current node for hierarchical structure
                if (node.Type == "rule" || node.Type == "discount")
                {
                    currentNode = node;
                }
            }
        }

        return root;
    }

    private TraceNode? ParseStepToNode(string step)
    {
        var stepLower = step.ToLowerInvariant();
        
        if (stepLower.Contains("base price"))
        {
            return new TraceNode
            {
                Type = "base-price",
                Label = "Base Price",
                Value = ExtractPrice(step),
                Impact = "high"
            };
        }
        
        if (stepLower.Contains("applied") || stepLower.Contains("agreement"))
        {
            return new TraceNode
            {
                Type = "agreement",
                Label = "Trade Agreement Applied",
                Value = step,
                Impact = "high"
            };
        }
        
        if (stepLower.Contains("discount") || stepLower.Contains("rabatt"))
        {
            return new TraceNode
            {
                Type = "discount",
                Label = "Discount Applied",
                Value = ExtractPercent(step),
                Impact = "medium"
            };
        }
        
        if (stepLower.Contains("campaign"))
        {
            return new TraceNode
            {
                Type = "campaign",
                Label = "Campaign Discount",
                Value = step,
                Impact = "medium"
            };
        }
        
        if (stepLower.Contains("guardrail") || stepLower.Contains("cost"))
        {
            return new TraceNode
            {
                Type = "guardrail",
                Label = "Cost Guardrail",
                Value = step,
                Impact = "high"
            };
        }
        
        if (stepLower.Contains("rounding"))
        {
            return new TraceNode
            {
                Type = "rounding",
                Label = "Market Rounding",
                Value = step,
                Impact = "low"
            };
        }
        
        // Default: informational step
        return new TraceNode
        {
            Type = "info",
            Label = "Info",
            Value = step,
            Impact = "low"
        };
    }

    private string ExtractPrice(string step)
    {
        // Extract price from step like "Base Price: 100.00 EUR"
        var match = System.Text.RegularExpressions.Regex.Match(step, @"(\d+\.?\d*)");
        return match.Success ? match.Value : "";
    }

    private string ExtractPercent(string step)
    {
        // Extract percentage from step
        var match = System.Text.RegularExpressions.Regex.Match(step, @"(\d+\.?\d*)%");
        return match.Success ? match.Value : "";
    }

    private List<TopFactor> ExtractTopFactors(List<string> steps, PriceCalculationResult result)
    {
        var factors = new List<TopFactor>();
        
        // Price agreement impact
        if (!string.IsNullOrEmpty(result.AppliedPriceAgreementId))
        {
            factors.Add(new TopFactor
            {
                Factor = "Trade Agreement (Price)",
                Impact = result.BasePrice != 0 ? Math.Abs((result.FinalPrice - result.BasePrice) / result.BasePrice * 100m) : 0m,
                Description = $"Applied agreement {result.AppliedPriceAgreementId}"
            });
        }
        
        // Discount impact
        if (result.LineDiscountPercent > 0)
        {
            factors.Add(new TopFactor
            {
                Factor = "Line Discount",
                Impact = result.LineDiscountPercent,
                Description = $"{result.LineDiscountPercent:N2}% discount applied"
            });
        }
        
        // Campaign impact (if present in steps)
        var campaignStep = steps.FirstOrDefault(s => s.ToLowerInvariant().Contains("campaign"));
        if (campaignStep != null)
        {
            factors.Add(new TopFactor
            {
                Factor = "Campaign Discount",
                Impact = 5m, // Estimated impact
                Description = campaignStep
            });
        }
        
        // Cost guardrail impact (if present)
        var guardrailStep = steps.FirstOrDefault(s => s.ToLowerInvariant().Contains("guardrail"));
        if (guardrailStep != null)
        {
            factors.Add(new TopFactor
            {
                Factor = "Cost Guardrail",
                Impact = 10m, // Estimated impact
                Description = guardrailStep
            });
        }
        
        return factors.OrderByDescending(f => f.Impact).Take(5).ToList();
    }

    private List<string> BuildDeltaExplanations(PricingTraceV2 before, PricingTraceV2 after)
    {
        var explanations = new List<string>();
        
        if (before.FinalPrice != after.FinalPrice)
        {
            var delta = after.FinalPrice - before.FinalPrice;
            var deltaPercent = before.FinalPrice != 0 ? (delta / before.FinalPrice * 100m) : 0m;
            explanations.Add($"Final price changed by {delta:N2} ({deltaPercent:+#.##;-#.##;0}%)");
        }
        
        if (before.LineDiscountPercent != after.LineDiscountPercent)
        {
            var delta = after.LineDiscountPercent - before.LineDiscountPercent;
            explanations.Add($"Line discount changed by {delta:+#.##;-#.##;0}%");
        }
        
        if (before.AppliedPriceAgreementId != after.AppliedPriceAgreementId)
        {
            explanations.Add($"Price agreement changed: {before.AppliedPriceAgreementId ?? "none"} → {after.AppliedPriceAgreementId ?? "none"}");
        }
        
        if (before.AppliedLineDiscAgreementId != after.AppliedLineDiscAgreementId)
        {
            explanations.Add($"Discount agreement changed: {before.AppliedLineDiscAgreementId ?? "none"} → {after.AppliedLineDiscAgreementId ?? "none"}");
        }
        
        // Compare top factors
        var beforeTop = before.TopFactors.FirstOrDefault()?.Factor ?? "";
        var afterTop = after.TopFactors.FirstOrDefault()?.Factor ?? "";
        if (beforeTop != afterTop)
        {
            explanations.Add($"Top factor changed: {beforeTop} → {afterTop}");
        }
        
        return explanations;
    }
}

public class PricingTraceV2
{
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }
    public decimal LineDiscountPercent { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public string? AppliedPriceAgreementId { get; set; }
    public string? AppliedLineDiscAgreementId { get; set; }
    public TraceNode DecisionTree { get; set; } = new();
    public List<TopFactor> TopFactors { get; set; } = new();
    public List<string> Steps { get; set; } = new(); // Backward compatibility
}

public class TraceNode
{
    public string Type { get; set; } = ""; // root, base-price, agreement, discount, campaign, guardrail, rounding, info
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
    public string Impact { get; set; } = ""; // high, medium, low
    public TraceNode? Parent { get; set; }
    public List<TraceNode> Children { get; set; } = new();
}

public class TopFactor
{
    public string Factor { get; set; } = "";
    public decimal Impact { get; set; } // Percentage or absolute value
    public string Description { get; set; } = "";
}

public class PricingTraceDelta
{
    public decimal PriceDelta { get; set; }
    public decimal PriceDeltaPercent { get; set; }
    public decimal DiscountDelta { get; set; }
    public PricingTraceV2 Before { get; set; } = new();
    public PricingTraceV2 After { get; set; } = new();
    public List<string> Explanations { get; set; } = new();
}

