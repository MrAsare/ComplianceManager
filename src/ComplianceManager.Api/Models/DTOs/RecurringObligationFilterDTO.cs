using ComplianceManager.Api.Enums;

public class RecurringObligationFilterDTO
{
    public string? Search { get; set; }
    public DateOnly? dueFrom { get; set; }
    public DateOnly? dueTo { get; set; }
    public bool? isActive { get; set; }
    public bool? hasAttachments { get; set; }
    public RecurrenceFrequency? recurrenceFrequency { get; set; }

}
