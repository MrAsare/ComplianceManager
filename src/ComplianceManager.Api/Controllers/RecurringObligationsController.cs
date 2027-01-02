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

    private readonly ILogger<RecurringObligationsController> _logger;
    public RecurringObligationsController(AppDbContext db,
        IAttachmentService attachmentService,
        ILogger<RecurringObligationsController> logger
    )
    {
        _db = db;
        _attachmentService = attachmentService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] RecurringObligationFilterDTO searchParams
    )
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        _logger.LogInformation("Finding Recurring Obligations");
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
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        _logger.LogInformation("Finding Recurring Obligation {id} ", id);
        var obligation = await new RecurringObligationQueryBuilder(_db.RecurringObligations)
            .OwnedBy(ownerId)
            .WithId(id)
            .Build()
            .Include(obligation => obligation.Obligations)
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation is null)
        {
            _logger.LogWarning("Recurring obligation {id} not found", id);
            return NotFound();
        }

        return Ok(obligation);
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateRecurringObligationDTO obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        _logger.LogInformation("Creating recurring obligation");
        var recurringObligation = new RecurringObligation(
            obligationDTO,
            ownerId
        );

        _db.RecurringObligations.Add(recurringObligation);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Uploading Attachments");
        var result = await _attachmentService.UploadAttachmentsToS3AndDB(true, recurringObligation.Id, attachments);

        if (!result.Success)
        {
            _logger.LogWarning("Failed to upload attachments");
            _db.RecurringObligations.Remove(recurringObligation);
            await _db.SaveChangesAsync();
            return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
        }

        _logger.LogInformation("Creating Obligation");
        _db.Obligations.Add(new Obligation(recurringObligation));

        _logger.LogInformation("Creating history entry for recurring obligation");
        _db.ActivityHistory.Add(Util.Util.CreateHistoryFromAction(recurringObligation, ActionType.Create));
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = recurringObligation.Id }, recurringObligation);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateRecurringObligationDTO obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        _logger.LogInformation("Retrieving Recurring Obligation {id}", id);
        var recurringObligation = await new RecurringObligationQueryBuilder(_db.RecurringObligations)
        .OwnedBy(ownerId)
        .WithId(id)
        .Build()
        .Include(obligation => obligation.Obligations)
        .FirstOrDefaultAsync();

        if (recurringObligation is null)
        {
            _logger.LogWarning("Recurring obligation {id} not found", id);
            return NotFound();
        }

        _logger.LogInformation("Uploading attachements for recurring obligation {id}", id);
        var result = await _attachmentService.UploadAttachmentsToS3AndDB(true, recurringObligation.Id, attachments);
        await _db.SaveChangesAsync();

        if (!result.Success)
        {
            _logger.LogWarning("Failed to upload attachments");
            return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
        }

        _logger.LogInformation("Creating history entry for recurring obligation");
        var changes = Util.Util.GetChangesFromUpdate(obligationDTO, recurringObligation, attachments);
        var activityHistory = Util.Util.CreateHistoryFromUpdated(recurringObligation, changes);

        _logger.LogInformation("Applying updates using DTO");
        recurringObligation.ApplyUpdatesMutate(obligationDTO);


        _logger.LogInformation("Adding activity history");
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

        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }


        var obligation = await new RecurringObligationQueryBuilder(_db.RecurringObligations)
            .OwnedBy(ownerId)
            .WithId(id)
            .Build()
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation is null)
        {
            _logger.LogWarning("Recurring obligation {id} not found", id);
            return NotFound();
        }

        _logger.LogInformation("Deleting attachements for recurring obligation {id}", id);
        var result = await _attachmentService.DeleteAttachmentsFromS3AndDB(obligation.Attachments);

        if (!result.Success)
        {
            _logger.LogWarning("Failed to delete attachments");
            return StatusCode(500, result.ErrorMessage);
        }

        _logger.LogInformation("Creating history entry for recurring obligation");
        var activityHistory = Util.Util.CreateHistoryFromAction(obligation, ActionType.Delete);
        _logger.LogInformation("Adding activity history");
        _db.ActivityHistory.Add(activityHistory);
        _logger.LogInformation("Removing recurring obligation {id}", id);
        _db.RecurringObligations.Remove(obligation);

        await _db.SaveChangesAsync();
        return NoContent();
    }

}
