namespace ComplianceManager.Api.Models;

public class ObligationAttachment
{
    public int Id { get; set; }
    
    public int? ObligationId { get; set; }
    public int? RecurringObligationId { get; set; }
    // public Obligation Obligation { get; set; } = null!;
    // public string StoredFileName { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    // public string ContentType { get; set; } = "";
    // public long SizeBytes { get; set; }
    // public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}