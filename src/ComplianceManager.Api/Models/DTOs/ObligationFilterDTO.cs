public class ObligationFilterDTO
{
    public bool hasSearchValue()
    {
        return !string.IsNullOrEmpty(Search);
    }

    public bool hasDueFrom()
    {
        return dueFrom.HasValue;
    }




    public string? Search { get; set; }
    public DateOnly? dueFrom { get; set; }
    public DateOnly? dueTo { get; set; }
    public bool? isComplete { get; set; }

    public bool? isOverdue { get; set; }
    public bool? hasAttachments { get; set; }

}
