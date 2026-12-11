namespace ComplianceManager.Api.Models;
public class Obligation
{
    public string OwnerId { get; set; } = "";
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime DueOn { get; set; }
    public bool IsComplete {get; set;} = false;

    public ICollection<ObligationAttachment> Attachments { get; set; }
    = new List<ObligationAttachment>();
    public bool IsRecurring { get; set; }
    public string? RecurrenceFrequency { get; set; }

}


