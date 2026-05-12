namespace ConstructAPI.Models;

public class MaterialRequest
{
    public int RequestId { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public string? ProjectName { get; set; }
    public string? ProjectCode { get; set; }
    public int RequestedBy { get; set; }
    public string? RequestedByName { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime? RequiredDate { get; set; }
    public string Status { get; set; } = "Draft";
    public string? VoiceNoteUrl { get; set; }
    public string? VoiceLanguage { get; set; }
    public string? VoiceTranscript { get; set; }
    public string? AIExtractionJson { get; set; }
    public string? RequestNotes { get; set; }
    public string? ApprovalNotes { get; set; }
    public int? ReviewedBy { get; set; }
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? AutoSavedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<RequestLineItem> LineItems { get; set; } = [];
}
