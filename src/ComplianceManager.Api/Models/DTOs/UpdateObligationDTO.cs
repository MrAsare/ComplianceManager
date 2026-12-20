public class UpdateObligationDto
{
    public string? Title { get; set; } = "";
    public DateOnly? DueOn { get; set; }
    public bool? IsComplete { get; set; }

}
