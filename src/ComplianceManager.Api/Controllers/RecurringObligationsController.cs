using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
namespace ComplianceManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RecurringObligationsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAttachmentService _attachmentService;
    public RecurringObligationsController(AppDbContext db,
        IAttachmentService attachmentService
    )
    {
        _db = db;
        _attachmentService = attachmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] RecurringObligationFilterDTO searchParams
    )
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var obligations = await new RecurringObligationQueryBuilder(_db.RecurringObligations)
        .OwnedBy(ownerId)
        .FilterByDto(searchParams)
        .Build()
        .Include(obligation => obligation.Obligations)
        .Include(obligation => obligation.Attachments)
        .ToListAsync();

        return Ok(obligations);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {

        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var obligation = await new RecurringObligationQueryBuilder(_db.RecurringObligations)
            .OwnedBy(ownerId)
            .WithId(id)
            .Build()
            .Include(obligation => obligation.Obligations)
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation is null)
            return NotFound();

        return Ok(obligation);
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateRecurringObligationDTO obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var recurringObligation = new RecurringObligation(
            obligationDTO,
            ownerId
        );

        _db.RecurringObligations.Add(recurringObligation);
        await _db.SaveChangesAsync();

        var result = await _attachmentService.UploadAttachmentsToS3AndDB(true, recurringObligation.Id, attachments);

        if (!result.Success)
        {
            _db.RecurringObligations.Remove(recurringObligation);
            await _db.SaveChangesAsync();
            return StatusCode(500, result.ErrorMessage);
        }

        _db.Obligations.Add(new Obligation(recurringObligation));
        _db.ActivityHistory.Add(Util.Util.CreateHistoryFromAction(recurringObligation, ActionType.Create));
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = recurringObligation.Id }, recurringObligation);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateRecurringObligationDTO obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();


        var recurringObligation = await new RecurringObligationQueryBuilder(_db.RecurringObligations)
        .OwnedBy(ownerId)
        .WithId(id)
        .Build()
        .Include(obligation => obligation.Obligations)
        .FirstOrDefaultAsync();

        if (recurringObligation == null)
        {
            return NotFound();
        }

        var result = await _attachmentService.UploadAttachmentsToS3AndDB(true, recurringObligation.Id, attachments);
        await _db.SaveChangesAsync();

        if (!result.Success)
        {
            return StatusCode(500, result.ErrorMessage);
        }

        var changes = Util.Util.GetChangesFromUpdate(obligationDTO, recurringObligation, attachments);
        var activityHistory = Util.Util.CreateHistoryFromUpdated(recurringObligation, changes);

        if (!string.IsNullOrWhiteSpace(obligationDTO.Title))
            recurringObligation.Title = obligationDTO.Title;

        if (obligationDTO.DueOn.HasValue)
            recurringObligation.DueOn = obligationDTO.DueOn.Value;

        if (obligationDTO.IsActive.HasValue)
            recurringObligation.IsActive = obligationDTO.IsActive.Value;

        if (obligationDTO.RecurrenceFrequency.HasValue)
            recurringObligation.RecurrenceFrequency = obligationDTO.RecurrenceFrequency.Value;

        if (activityHistory.Changes != null)
        {
            _db.ActivityHistory.Add(
                activityHistory
            );
        }

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var obligation = await new RecurringObligationQueryBuilder(_db.RecurringObligations)
            .OwnedBy(ownerId)
            .WithId(id)
            .Build()
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation == null)
        {
            return NotFound();
        }

        var result = await _attachmentService.DeleteAttachmentsFromS3AndDB(obligation.Attachments);

        if (!result.Success)
        {
            return StatusCode(500, result.ErrorMessage);
        }

        var activityHistory = Util.Util.CreateHistoryFromAction(obligation, ActionType.Delete);
        _db.ActivityHistory.Add(activityHistory);
        _db.RecurringObligations.Remove(obligation);

        await _db.SaveChangesAsync();
        return NoContent();
    }

}
