using System.ComponentModel.DataAnnotations;

namespace ConstructAPI.DTOs;

public class CreateProjectDto
{
    [Required, MaxLength(50)]
    public string ProjectCode { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string ProjectName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ClientName { get; set; }

    [MaxLength(300)]
    public string? SiteLocation { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [Required]
    public int CreatedBy { get; set; }
}

public class UpdateProjectDto
{
    [Required, MaxLength(300)]
    public string ProjectName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? ClientName { get; set; }

    [MaxLength(300)]
    public string? SiteLocation { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [Required, MaxLength(50)]
    public string Status { get; set; } = "Active";
}
