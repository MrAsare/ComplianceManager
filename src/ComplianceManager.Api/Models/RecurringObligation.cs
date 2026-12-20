using ComplianceManager.Api.Enums;

namespace ComplianceManager.Api.Models;
public class RecurringObligation
{
    public string OwnerId { get; set; } = "";
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateOnly DueOn { get; set; }
    public RecurrenceFrequency RecurrenceFrequency { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Obligation> Obligations { get; set; }
    = new List<Obligation>();

    public ICollection<ObligationAttachment> Attachments { get; set; }
        = new List<ObligationAttachment>();

}


