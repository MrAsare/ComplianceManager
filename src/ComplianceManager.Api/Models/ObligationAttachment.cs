using System.Text.Json.Serialization;

namespace ComplianceManager.Api.Models;

public class ObligationAttachment
{
    public int Id { get; set; }

    public int? ObligationId { get; set; }
    public int? RecurringObligationId { get; set; }

    [JsonIgnore]
    public Obligation? Obligation { get; set; }
    [JsonIgnore]
    public RecurringObligation? RecurringObligation { get; set; }

    public string S3ObjectKey { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    // public string ContentType { get; set; } = "";
    // public long SizeBytes { get; set; }
    // public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
