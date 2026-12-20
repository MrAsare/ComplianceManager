using ComplianceManager.Api.Enums;

public class UpdateRecurringObligationDTO
{
    public string? Title { get; set; } = "";
    public DateOnly? DueOn { get; set; }

    public bool? IsActive { get; set; }

    public RecurrenceFrequency? RecurrenceFrequency { get; set; }

}
