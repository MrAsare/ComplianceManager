using Amazon.S3.Model;
using ComplianceManager.Api.Enums;

namespace ComplianceManager.Api.Models;
public class RecurringObligation : ITrackableEntity
{
    public RecurringObligation() { }
    public RecurringObligation(CreateRecurringObligationDTO obligationDto, string ownerId)
    {
        Title = obligationDto.Title;
        DueOn = obligationDto.DueOn;
        RecurrenceFrequency = obligationDto.RecurrenceFrequency;
        OwnerId = ownerId;
        IsActive = true;
    }

    public void ApplyUpdatesMutate(UpdateRecurringObligationDTO dto)
    {

        if (!string.IsNullOrWhiteSpace(dto.Title))
            Title = dto.Title;

        if (dto.DueOn.HasValue)
            DueOn = dto.DueOn.Value;

        if (dto.IsActive.HasValue)
            IsActive = dto.IsActive.Value;

        if (dto.RecurrenceFrequency.HasValue)
            RecurrenceFrequency = dto.RecurrenceFrequency.Value;

    }

    public string OwnerId { get; set; } = "";
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateOnly DueOn { get; set; }
    public RecurrenceFrequency RecurrenceFrequency { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Obligation> Obligations { get; set; }
    = new List<Obligation>();

    public ICollection<ObligationAttachment> Attachments { get; set; }
        = new List<ObligationAttachment>();

}


