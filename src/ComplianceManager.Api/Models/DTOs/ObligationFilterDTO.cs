public class ObligationFilterDTO
{

    public string? Search { get; set; }
    public DateOnly? dueFrom { get; set; }
    public DateOnly? dueTo { get; set; }
    public bool? isComplete { get; set; } = false;

    public bool? isOverdue { get; set; }
    public bool? hasAttachments { get; set; }

}
