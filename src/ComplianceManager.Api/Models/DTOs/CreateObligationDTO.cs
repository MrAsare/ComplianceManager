public class CreateObligationDto
{
    public string Title { get; set; } = "";
    public DateTime DueOn { get; set; }
    public bool IsComplete {get; set;} = false;
    public bool IsRecurring { get; set; }
    public string? RecurrenceFrequency { get; set; }
}