using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using System.Net.Mail;
using Microsoft.Extensions.Azure;
namespace ComplianceManager.Api.Controllers;

[Authorize]
[ApiController]
[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
public class AttachmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IFileStorageService _fileStorage;

    private readonly ILogger<AttachmentsController> _logger;

    public AttachmentsController(AppDbContext db,
    IFileStorageService fileStorage,
    ILogger<AttachmentsController> logger
    )
    {
        _db = db;
        _fileStorage = fileStorage;
        _logger = logger;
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

        var attachment = await _db.ObligationAttachments
            .FindAsync(id);

        if (attachment == null)
        {
            _logger.LogInformation(
                "Attachment {id} not found", id);
            return NotFound();
        }

        bool belongsToUser = false;

        //Use linked Obligation and Recurring instead of checking IDs?
        if (attachment.ObligationId.HasValue)
        {
            belongsToUser = await _db.Obligations
                .AnyAsync(obligation =>
                    obligation.Id == attachment.ObligationId &&
                    obligation.OwnerId == ownerId);
        }
        else if (attachment.RecurringObligationId.HasValue)
        {
            belongsToUser = await _db.RecurringObligations
                .AnyAsync(recurringObligation =>
                    recurringObligation.Id == attachment.RecurringObligationId &&
                    recurringObligation.OwnerId == ownerId);
        }

        if (!belongsToUser)
        {
            _logger.LogWarning("Access Forbidden - User does not own attachment {id} ", id);
            return Forbid();
        }

        try
        {
            await _fileStorage.DeleteAsync(attachment.S3ObjectKey);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting attachment {id}, {exception}", id, ex.StackTrace);
            return StatusCode(
            StatusCodes.Status500InternalServerError,
            "Failed to delete attachment."
        );
        }

        _logger.LogInformation("Removing attachment {id}", id);
        _db.ObligationAttachments.Remove(attachment);
        await _db.SaveChangesAsync();

        var entityId = 0;
        var entityType = "";

        if (attachment.ObligationId.HasValue)
        {
            entityId = attachment.ObligationId.Value;
            entityType = "Obligation";
        }
        else if (attachment.RecurringObligationId.HasValue)
        {
            entityId = attachment.RecurringObligationId.Value;
            entityType = "RecurringObligation";
        }
        else
        {
            _logger.LogCritical("Attachment {id} had no matching Obligation/Recurring. Should never happen", id);
            return NotFound();
        }

        var changes = new List<ActivityChange>();
        ActivityChange attachmentsChange = new()
        {
            PropertyName = "Attachment",
            OldValue = attachment.OriginalFileName,
            NewValue = ""
        };
        changes.Add(attachmentsChange);

        _logger.LogInformation("Adding history to attachment {id}", id);
        _db.ActivityHistory.Add(
            new ActivityHistory
            {
                OwnerId = ownerId,
                Timestamp = DateTime.UtcNow,
                EntityId = entityId,
                EntityType = entityType,
                Action = ActionType.Delete,
                Description = "Attachment Removed",
                Changes = changes
            }
        );


        await _db.SaveChangesAsync();

        return NoContent();

    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteAttachmentsDTO dto)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        var attachments = await _db.ObligationAttachments
            .Where(att => dto.AttachmentIds.Contains(att.Id))
            .Where(att =>
                (att.Obligation != null && att.Obligation.OwnerId == ownerId) ||
                (att.RecurringObligation != null && att.RecurringObligation.OwnerId == ownerId))
            .Include(att => att.Obligation)
            .Include(att => att.RecurringObligation)
            .ToListAsync();

        if (attachments == null)
        {
            _logger.LogInformation(
                "Attachments not found");
            return NotFound();
        }

        //If all the attachments do not exist
        if (dto.AttachmentIds.Count() != attachments.Count())
        {
            _logger.LogCritical("Some or all attachments not found");
            return StatusCode(
            StatusCodes.Status500InternalServerError,
            "Couldn't delete all attachments"
            );
        }

        var idsToDelete = attachments.Select(att => att.S3ObjectKey).ToList();

        try
        {
            _logger.LogInformation("Deleting attachments from AWS {idsToDelete}", idsToDelete);
            await _fileStorage.DeleteAsync(idsToDelete);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting attachments {idsToDelete}, {exception}", idsToDelete, ex.StackTrace);
            return StatusCode(
            StatusCodes.Status500InternalServerError,
            "Failed to delete attachment."
        );
        }

        var changes = new List<ActivityChange>();

        var firstAttachment = attachments.FirstOrDefault();
        if (firstAttachment == null)
        {
            _logger.LogWarning("No attachment found");
            return NotFound();
        }

        var obligationId = firstAttachment.ObligationId;
        var recurringObligationId = firstAttachment.RecurringObligationId;

        bool sameParent = attachments.All(a =>
            a.ObligationId == obligationId &&
            a.RecurringObligationId == recurringObligationId
        );

        if (!sameParent)
        {
            _logger.LogWarning("Attachments must belong to the same obligation");
            return BadRequest("Attachments must belong to the same obligation");
        }
        var entityId = obligationId.HasValue ? obligationId.Value : (recurringObligationId.HasValue ? recurringObligationId.Value : -1);
        var entityType = obligationId.HasValue ? "Obligation" : (recurringObligationId.HasValue ? "RecurringObligation" : null);

        if (entityId < 0)
        {
            _logger.LogWarning("Attachments must belong to an obligation");
            return BadRequest("Attachments must belong to an obligation");
        }
        if (entityType == null)
        {
            _logger.LogWarning("Attachment Obligations must have a type");
            return BadRequest("Attachment Obligations must have a type");
        }
        attachments.ForEach(attachment =>
        {

            ActivityChange attachmentsChange = new()
            {
                PropertyName = "Attachment",
                OldValue = attachment.OriginalFileName,
                NewValue = ""
            };
            changes.Add(attachmentsChange);
        });


        _logger.LogInformation("Adding history to {entityType} {id}", entityType, entityId);

        _db.ActivityHistory.Add(
           new ActivityHistory
           {
               OwnerId = ownerId,
               Timestamp = DateTime.UtcNow,
               EntityId = entityId,
               EntityType = entityType,
               Action = ActionType.Delete,
               Description = "Attachment Removed",
               Changes = changes
           });

        //Can fail - Undo changes etc and return early if failed
        _logger.LogInformation("Removing attachments from database {attachments}", attachments.ToString());
        _db.ObligationAttachments.RemoveRange(attachments);
        await _db.SaveChangesAsync();

        return NoContent();

    }

    [HttpGet("{id}")]
    public async Task<IActionResult> AccessFile(int id)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        var attachment = await _db.ObligationAttachments
            .FindAsync(id);

        if (attachment == null)
        {
            _logger.LogWarning("Attachment not found");
            return NotFound();
        }

        bool belongsToUser = false;

        if (attachment.ObligationId.HasValue)
        {
            belongsToUser = await _db.Obligations
                .AnyAsync(obligation =>
                    obligation.Id == attachment.ObligationId &&
                    obligation.OwnerId == ownerId);
        }
        else if (attachment.RecurringObligationId.HasValue)
        {
            belongsToUser = await _db.RecurringObligations
                .AnyAsync(recurringObligation =>
                    recurringObligation.Id == attachment.RecurringObligationId &&
                    recurringObligation.OwnerId == ownerId);
        }

        if (!belongsToUser)
        {
            _logger.LogWarning("Access Forbidden - User does not own attachment {id} ", id);
            return Forbid();
        }


        _logger.LogInformation("Generating access url");
        var tempAccessURL = new { Url = _fileStorage.GenerateAccessURL(attachment.S3ObjectKey) };

        return Ok(tempAccessURL);

    }

}
