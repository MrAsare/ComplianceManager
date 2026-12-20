using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using ComplianceManager.Api.Util;
using ComplianceManager.Api.Migrations;
using Amazon.Auth.AccessControlPolicy;
namespace ComplianceManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ObligationsController : ControllerBase
{
    private readonly AppDbContext _db;

    private readonly IAttachmentService _attachmentService;
    public ObligationsController(AppDbContext db,
        IAttachmentService attachmentService
    )
    {
        _db = db;
        _attachmentService = attachmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ObligationFilterDTO searchParams
        )

    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var query = _db.Obligations
            .Where(obligation => obligation.OwnerId == ownerId);



        if (searchParams is not null)
        {

            //Eventually move this elsewhere
            if (searchParams.Search is not null)
            {
                query = query.Where(o => o.Title.Contains(searchParams.Search));
            }

            if (searchParams.isComplete.HasValue)
            {
                query = query.Where(o => o.IsComplete == searchParams.isComplete);
            }

            if (searchParams.isOverdue.HasValue)
            {
                query = query.Where(o => o.DueOn < DateOnly.FromDateTime(DateTime.Today) && !o.IsComplete);
            }

            if (searchParams.dueFrom.HasValue && searchParams.dueTo.HasValue)
            {
                query = query.Where(o => searchParams.dueFrom <= o.DueOn && o.DueOn <= searchParams.dueTo);
            }

            if (searchParams.hasAttachments.HasValue)
            {
                query = query.Where(o => o.Attachments.Count() > 0);
            }

        }

        var obligations = await query
        .Include(obligation => obligation.Attachments)
        .OrderBy(o => o.DueOn)
        .ToListAsync();

        return Ok(obligations);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {

        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var obligation = await _db.Obligations
            .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation is null)
            return NotFound();

        return Ok(obligation);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateObligationDto obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var obligation = new Obligation(obligationDTO, ownerId);
        _db.Obligations.Add(obligation);
        await _db.SaveChangesAsync();

        var result = await _attachmentService.UploadAttachmentsToS3AndDB(false, obligation.Id, attachments);
        await _db.SaveChangesAsync();

        if (!result.Success)
        {
            _db.Obligations.Remove(obligation);
            await _db.SaveChangesAsync();
            return StatusCode(500, result.ErrorMessage);
        }

        var activityHistory = Util.Util.CreateHistoryFromAction(obligation, ActionType.Create);
        _db.ActivityHistory.Add(activityHistory);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = obligation.Id }, obligation);
    }



    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateObligationDto obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var obligation = await _db.Obligations
            .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation == null)
        {
            return NotFound();
        }

        var result = await _attachmentService.UploadAttachmentsToS3AndDB(false, obligation.Id, attachments);
        await _db.SaveChangesAsync();

        if (!result.Success)
        {
            return StatusCode(500, result.ErrorMessage);
        }

        var changes = Util.Util.GetChangesFromUpdate(obligationDTO, obligation, attachments);
        ActivityHistory activityHistory = Util.Util.CreateHistoryFromUpdated(obligation, changes);
        obligation.ApplyUpdatesMutate(obligationDTO);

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

        var obligation = await _db.Obligations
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

        var activityHistory = Util.Util.CreateHistoryFromAction(obligation, ActionType.Delete);
        _db.ActivityHistory.Add(activityHistory);
        _db.Obligations.Remove(obligation);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
