

using ComplianceManager.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;

public class ObligationQueryBuilder : QueryBuilder<Obligation>
{

    public ObligationQueryBuilder(DbSet<Obligation> dbSet)
    : base(dbSet)
    {
    }
    public ObligationQueryBuilder FilterSearch(string? search)
    {
        if (search is not null)
        {
            _query = _query.Where(o => o.Title.Contains(search));
        }

        return this;
    }

    public ObligationQueryBuilder FilterCompletion(bool? isComplete)
    {
        if (isComplete.HasValue)
        {
            _query = _query.Where(o => o.IsComplete == isComplete.Value);
        }

        return this;
    }

    public ObligationQueryBuilder FilterOverdue(bool? isOverdue)
    {
        if (isOverdue.HasValue)
        {
            _query = _query.Where(o => (o.DueOn < DateOnly.FromDateTime(DateTime.Today) && !o.IsComplete) == isOverdue.Value);
        }

        return this;
    }

    public ObligationQueryBuilder FilterDueBetween(DateOnly? dueFrom, DateOnly? dueTo)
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

    public ObligationQueryBuilder FilterHasAttachments(bool? hasAttachments)
    {

        if (hasAttachments.HasValue)
        {
            _query = _query.Where(o => o.Attachments.Any() == hasAttachments.Value);
        }

        return this;
    }

    public ObligationQueryBuilder FilterByDto(ObligationFilterDTO dto)
    {

        FilterSearch(dto.Search)
        .FilterCompletion(dto.isComplete)
        .FilterOverdue(dto.isOverdue)
        .FilterDueBetween(dto.dueFrom, dto.dueTo)
        .FilterHasAttachments(dto.hasAttachments);

        return this;
    }

    public ObligationQueryBuilder OwnedBy(string ownerId)
    {
        _query = _query.Where(o => o.OwnerId == ownerId);
        return this;
    }

    public ObligationQueryBuilder WithId(int id)
    {
        _query = _query.Where(o => o.Id == id);
        return this;
    }





}
