namespace ConstructAPI.Models;

public class RequestLineItem
{
    public int LineItemId { get; set; }
    public int RequestId { get; set; }
    public int? MaterialId { get; set; }
    public string? MaterialName { get; set; }
    public string? MaterialCode { get; set; }
    public string ItemDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "Nos";
    public decimal? UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal? AIConfidence { get; set; }
    public bool IsAIExtracted { get; set; }
    public bool IsManuallyAdded { get; set; }
    public int SortOrder { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
