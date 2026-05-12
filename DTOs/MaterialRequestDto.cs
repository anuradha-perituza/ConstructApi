using System.ComponentModel.DataAnnotations;

namespace ConstructAPI.DTOs;

public class CreateRequestDto
{
    [Required]
    public int ProjectId { get; set; }

    [Required]
    public int RequestedBy { get; set; }

    public DateTime? RequiredDate { get; set; }

    [MaxLength(500)]
    public string? VoiceNoteUrl { get; set; }

    [MaxLength(50)]
    public string? VoiceLanguage { get; set; }

    public string? VoiceTranscript { get; set; }
    public string? AIExtractionJson { get; set; }

    [MaxLength(1000)]
    public string? RequestNotes { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "Draft";
}

public class UpdateRequestStatusDto
{
    [Required, MaxLength(50)]
    public string NewStatus { get; set; } = string.Empty;

    [Required]
    public int ChangedBy { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }
}

public class AutoSaveRequestDto
{
    public string? VoiceNoteUrl { get; set; }
    public string? VoiceTranscript { get; set; }
    public string? AIExtractionJson { get; set; }

    [MaxLength(1000)]
    public string? RequestNotes { get; set; }
}
