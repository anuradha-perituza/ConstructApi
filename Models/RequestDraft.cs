namespace ConstructAPI.Models;

public class RequestDraft
{
    public int DraftId { get; set; }
    public int RequestId { get; set; }
    public string? RequestNumber { get; set; }
    public int ProjectId { get; set; }
    public int SavedBy { get; set; }
    public string? SavedByName { get; set; }
    public string? DraftLabel { get; set; }
    public DateTime LastSavedAt { get; set; }
    public DateTime? AutoSavedAt { get; set; }
    public string? RequestNotes { get; set; }
    public string? DraftAction { get; set; }
    public int ItemCount { get; set; }
}
