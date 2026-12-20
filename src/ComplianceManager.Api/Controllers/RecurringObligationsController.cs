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

        var query = _db.RecurringObligations
            .Where(obligation => obligation.OwnerId == ownerId);

        if (searchParams.Search is not null)
        {
            query = query.Where(o => o.Title.Contains(searchParams.Search));
        }

        if (searchParams.isActive.HasValue)
        {
            query = query.Where(o => o.IsActive == searchParams.isActive);
        }

        if (searchParams.recurrenceFrequency.HasValue)
        {
            query = query.Where(o => o.RecurrenceFrequency == searchParams.recurrenceFrequency);
        }

        // if (searchParams.dueFrom.HasValue && searchParams.dueTo.HasValue)
        // {
        //     query = query.Where(o => searchParams.dueFrom <= o.DueOn && o.DueOn <= searchParams.dueTo);
        // }

        if (searchParams.hasAttachments.HasValue)
        {
            query = query.Where(o => searchParams.hasAttachments.Value ? o.Attachments.Count >= 1 : o.Attachments.Count < 1);
        }

        var obligations = await query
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

        var obligation = await _db.RecurringObligations
            .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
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

        var recurringObligation = new RecurringObligation
        {
            Title = obligationDTO.Title,
            DueOn = obligationDTO.DueOn,
            OwnerId = ownerId,
            RecurrenceFrequency = obligationDTO.RecurrenceFrequency,
        };

        _db.RecurringObligations.Add(recurringObligation);

        await _db.SaveChangesAsync();

        var result = await _attachmentService.UploadAttachmentsToS3AndDB(true, recurringObligation.Id, attachments);

        await _db.SaveChangesAsync();

        if (!result.Success)
        {
            _db.RecurringObligations.Remove(recurringObligation);
            await _db.SaveChangesAsync();
            return StatusCode(500, result.ErrorMessage);
        }

        var obligation = new Obligation
        {
            Title = obligationDTO.Title,
            DueOn = obligationDTO.DueOn,
            OwnerId = ownerId,
            RecurringObligationId = recurringObligation.Id,
        };

        _db.Obligations.Add(obligation);
        await _db.SaveChangesAsync();

        _db.ActivityHistory.Add(
            new ActivityHistory
            {
                OwnerId = ownerId,
                Timestamp = DateTime.UtcNow,
                EntityId = recurringObligation.Id,
                EntityType = "RecurringObligation",
                Action = ActionType.Create,
                Description = "Created Recurring Obligation"
            }
        );
        await _db.SaveChangesAsync();

        _db.ActivityHistory.Add(
            new ActivityHistory
            {
                OwnerId = ownerId,
                Timestamp = DateTime.UtcNow,
                EntityId = obligation.Id,
                EntityType = "Obligation",
                Action = ActionType.Create,
                Description = "Created Obligation"
            }
        );
        await _db.SaveChangesAsync();


        return CreatedAtAction(nameof(GetById), new { id = recurringObligation.Id }, recurringObligation);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateRecurringObligationDTO obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var recurringObligation = await _db.RecurringObligations
            .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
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

        ActivityHistory activityHistory = new ActivityHistory
        {
            OwnerId = ownerId,
            Timestamp = DateTime.UtcNow,
            EntityId = recurringObligation.Id,
            EntityType = "RecurringObligation",
            Action = ActionType.Update,
            Description = "Updated Recurring",
            Changes = Util.Util.getChangesFromUpdate(obligationDTO, recurringObligation, attachments)
        };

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

        var obligation = await _db.RecurringObligations
            .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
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

        _db.RecurringObligations.Remove(obligation);
        await _db.SaveChangesAsync();
        return NoContent();

    }

    // [HttpPatch("{id}/completion")]
    // public async Task<IActionResult> MarkAsComplete(int id, [FromBody] UpdateObligationCompletionDto dto){
    //     var ownerId  = User.GetObjectId();
    //     if (ownerId is null) return Unauthorized();

    //     var obligation = await _db.Obligations
    //         .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
    //         .FirstOrDefaultAsync();


    //     if(obligation == null){
    //         return NotFound();
    //     }

    //     obligation.IsComplete = dto.IsComplete;
    //     await _db.SaveChangesAsync();

    //     return NoContent();
    // }

}
