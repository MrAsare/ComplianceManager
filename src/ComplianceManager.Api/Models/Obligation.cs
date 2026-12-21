namespace ComplianceManager.Api.Models;
public class Obligation : ITrackableEntity
{
    //Idk why nothing works if this is removed - Do not touch for now
    public Obligation() { }

    public void ApplyUpdatesMutate(UpdateObligationDto dto)
    {

        if (!string.IsNullOrWhiteSpace(dto.Title))
            Title = dto.Title;

        if (dto.DueOn.HasValue)
            DueOn = dto.DueOn.Value;

        if (dto.IsComplete.HasValue)
            IsComplete = dto.IsComplete.Value;

    }
    public Obligation(CreateObligationDto obligationDto, string ownerId)
    {
        Title = obligationDto.Title;
        DueOn = obligationDto.DueOn;
        OwnerId = ownerId;
        IsComplete = false;
    }

    public Obligation(CreateRecurringObligationDTO obligationDto, string ownerId, int RecurringId)
    {
        Title = obligationDto.Title;
        DueOn = obligationDto.DueOn;
        OwnerId = ownerId;
        RecurringObligationId = RecurringId;
        IsComplete = false;
    }

    public Obligation(RecurringObligation obligation)
    {
        Title = obligation.Title;
        DueOn = obligation.DueOn;
        OwnerId = obligation.OwnerId;
        RecurringObligationId = obligation.Id;
        IsComplete = false;
    }

    public string OwnerId { get; set; }
    public int Id { get; set; }
    public string Title { get; set; }
    public DateOnly DueOn { get; set; }
    public bool IsComplete { get; set; }

    public ICollection<ObligationAttachment> Attachments { get; set; }
    = new List<ObligationAttachment>();
    public int? RecurringObligationId { get; set; }

}


