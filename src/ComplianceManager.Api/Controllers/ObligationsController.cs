using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using ComplianceManager.Api.Util;
namespace ComplianceManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ObligationsController : ControllerBase
{
    private readonly AppDbContext _db;

    private readonly IAttachmentService _attachmentService;

    private readonly ILogger<ObligationsController> _logger;
    public ObligationsController(AppDbContext db,
        IAttachmentService attachmentService,
        ILogger<ObligationsController> logger
    )
    {
        _db = db;
        _attachmentService = attachmentService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ObligationFilterDTO searchParams
        )

    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        _logger.LogInformation("Getting all obligations");
        var obligations = await new ObligationQueryBuilder(_db.Obligations)
        .OwnedBy(ownerId)
        .FilterByDto(searchParams)
        .Build()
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

        var obligation = await new ObligationQueryBuilder(_db.Obligations)
            .OwnedBy(ownerId)
            .WithId(id)
            .Build()
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation is null)
        {
            _logger.LogWarning("Obligation {id} not found", id);
            return NotFound();
        }

        return Ok(obligation);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateObligationDto obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        _logger.LogInformation("Creating obligation");
        var obligation = new Obligation(obligationDTO, ownerId);
        _db.Obligations.Add(obligation);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Uploading Attachments");
        var result = await _attachmentService.UploadAttachmentsToS3AndDB(false, obligation.Id, attachments);
        await _db.SaveChangesAsync();

        if (!result.Success)
        {
            _logger.LogWarning("Failed to upload attachments");
            _db.Obligations.Remove(obligation);
            await _db.SaveChangesAsync();
            return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
        }

        _logger.LogWarning("Creating history entry for {obligation}", obligation.Id);
        var activityHistory = Util.Util.CreateHistoryFromAction(obligation, ActionType.Create);
        _db.ActivityHistory.Add(activityHistory);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = obligation.Id }, obligation);
    }



    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateObligationDto obligationDTO, [FromForm] List<IFormFile> attachments)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        var obligation = await new ObligationQueryBuilder(_db.Obligations)
            .OwnedBy(ownerId)
            .WithId(id)
            .Build()
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation is null)
        {
            _logger.LogWarning("Obligation {id} not found", id);
            return NotFound();
        }

        _logger.LogInformation("Uploading Attachments");
        var result = await _attachmentService.UploadAttachmentsToS3AndDB(false, obligation.Id, attachments);
        await _db.SaveChangesAsync();

        if (!result.Success)
        {
            _logger.LogWarning("Failed to upload attachments");
            return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
        }

        _logger.LogWarning("Creating history updates for {obligation}", obligation.Id);
        var changes = Util.Util.GetChangesFromUpdate(obligationDTO, obligation, attachments);
        ActivityHistory activityHistory = Util.Util.CreateHistoryFromUpdated(obligation, changes);
        obligation.ApplyUpdatesMutate(obligationDTO);

        if (activityHistory.Changes != null)
        {
            _logger.LogWarning("Adding history updates to database");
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

        var obligation = await new ObligationQueryBuilder(_db.Obligations)
            .OwnedBy(ownerId)
            .WithId(id)
            .Build()
            .Include(obligation => obligation.Attachments)
            .FirstOrDefaultAsync();

        if (obligation == null)
        {
            _logger.LogWarning("Obligation {id} not found", id);
            return NotFound();
        }

        _logger.LogInformation("Deleting Attachments");
        var result = await _attachmentService.DeleteAttachmentsFromS3AndDB(obligation.Attachments);

        if (!result.Success)
        {
            _logger.LogWarning("Failed to upload attachments");
            return StatusCode(StatusCodes.Status500InternalServerError, result.ErrorMessage);
        }

        _logger.LogWarning("Creating history updates for {obligation}", obligation.Id);
        var activityHistory = Util.Util.CreateHistoryFromAction(obligation, ActionType.Delete);
        _db.ActivityHistory.Add(activityHistory);
        _db.Obligations.Remove(obligation);

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
