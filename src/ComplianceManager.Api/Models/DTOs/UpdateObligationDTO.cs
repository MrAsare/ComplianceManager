public class UpdateObligationDto
{
    public string Title { get; set; } = "";
    public DateTime DueOn { get; set; }
    public bool IsComplete {get; set;}
    public bool IsRecurring { get; set; }

    public string? RecurrenceFrequency { get; set; }

}