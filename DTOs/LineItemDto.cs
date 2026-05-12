using System.ComponentModel.DataAnnotations;

namespace ConstructAPI.DTOs;

public class CreateLineItemDto
{
    [Required]
    public int RequestId { get; set; }

    public int? MaterialId { get; set; }

    [Required, MaxLength(300)]
    public string ItemDescription { get; set; } = string.Empty;

    [Required, Range(0.001, double.MaxValue)]
    public decimal Quantity { get; set; }

    [MaxLength(50)]
    public string Unit { get; set; } = "Nos";

    public decimal? UnitPrice { get; set; }
    public decimal? AIConfidence { get; set; }
    public bool IsAIExtracted { get; set; }
    public bool IsManuallyAdded { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class UpdateLineItemDto
{
    public int? MaterialId { get; set; }

    [Required, MaxLength(300)]
    public string ItemDescription { get; set; } = string.Empty;

    [Required, Range(0.001, double.MaxValue)]
    public decimal Quantity { get; set; }

    [MaxLength(50)]
    public string Unit { get; set; } = "Nos";

    public decimal? UnitPrice { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class BulkInsertLineItemsDto
{
    [Required]
    public int RequestId { get; set; }

    [Required]
    public string ItemsJson { get; set; } = string.Empty;
}
