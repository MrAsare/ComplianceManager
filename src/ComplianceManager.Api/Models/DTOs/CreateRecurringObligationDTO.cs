using ComplianceManager.Api.Enums;

public class CreateRecurringObligationDTO
{
    public string Title { get; set; } = "";
    public DateTime DueOn { get; set; }

    public RecurrenceFrequency RecurrenceFrequency { get; set; }
}
