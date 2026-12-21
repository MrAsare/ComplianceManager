

using ComplianceManager.Api.Enums;
using ComplianceManager.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;

public class RecurringObligationQueryBuilder : QueryBuilder<RecurringObligation>
{

    public RecurringObligationQueryBuilder(DbSet<RecurringObligation> dbSet)
    : base(dbSet)
    {
    }
    public RecurringObligationQueryBuilder FilterSearch(string? search)
    {
        if (search is not null)
        {
            _query = _query.Where(o => o.Title.Contains(search));
        }

        return this;
    }

    public RecurringObligationQueryBuilder FilterActive(bool? isActive)
    {
        if (isActive.HasValue)
        {
            _query = _query.Where(o => o.IsActive == isActive.Value);
        }

        return this;
    }

    public RecurringObligationQueryBuilder FilterDueBetween(DateOnly? dueFrom, DateOnly? dueTo)
    {

        if (dueFrom.HasValue && dueTo.HasValue)
        {
            _query = _query.Where(o => dueFrom <= o.DueOn && o.DueOn <= dueTo);
        }
        else if (dueFrom.HasValue)
        {
            _query = _query.Where(o => dueFrom <= o.DueOn);
        }
        else if (dueTo.HasValue)
        {
            _query = _query.Where(o => o.DueOn <= dueTo);
        }
        return this;
    }

    public RecurringObligationQueryBuilder FilterHasAttachments(bool? hasAttachments)
    {

        if (hasAttachments.HasValue)
        {
            _query = _query.Where(o => o.Attachments.Any() == hasAttachments.Value);
        }

        return this;
    }

    public RecurringObligationQueryBuilder FilterByDto(RecurringObligationFilterDTO dto)
    {

        FilterSearch(dto.Search)
        .filterRecurrenceFrequency(dto.recurrenceFrequency)
        .FilterDueBetween(dto.dueFrom, dto.dueTo)
        .FilterActive(dto.isActive)
        .FilterHasAttachments(dto.hasAttachments);

        return this;
    }

    public RecurringObligationQueryBuilder OwnedBy(string ownerId)
    {
        _query = _query.Where(o => o.OwnerId == ownerId);
        return this;
    }

    public RecurringObligationQueryBuilder filterRecurrenceFrequency(RecurrenceFrequency? recurrenceFrequency)
    {
        if (recurrenceFrequency.HasValue)
        {
            _query = _query.Where(o => o.RecurrenceFrequency == recurrenceFrequency);
        }
        return this;
    }

    public RecurringObligationQueryBuilder WithId(int id)
    {
        _query = _query.Where(o => o.Id == id);
        return this;
    }

}
