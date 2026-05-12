namespace ConstructAPI.Models;

public class Material
{
    public int MaterialId { get; set; }
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string MaterialCode { get; set; } = string.Empty;
    public string MaterialName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DefaultUnit { get; set; } = "Nos";
    public decimal? UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
