using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using System.Net.Mail;
namespace ComplianceManager.Api.Controllers;

[Authorize]
[ApiController]
[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
public class AttachmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IFileStorageService _fileStorage;
    public AttachmentsController(AppDbContext db,
    IFileStorageService fileStorage
    )
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var attachment = await _db.ObligationAttachments
            .FindAsync(id);

        if (attachment == null)
            return NotFound();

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
            return Forbid();

        try
        {
            await _fileStorage.DeleteAsync(attachment.S3ObjectKey);
        }
        catch (Exception ex)
        {
            //Mark for deletion later in the future?
            Console.WriteLine("Error deleting attachment");
            Console.WriteLine(ex);
            return StatusCode(
            StatusCodes.Status500InternalServerError,
            "Failed to delete attachment."
        );
        }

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

        var changes = new List<ActivityChange>();
        ActivityChange attachmentsChange = new()
        {
            PropertyName = "Attachment",
            OldValue = attachment.OriginalFileName,
            NewValue = ""
        };
        changes.Add(attachmentsChange);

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

    [HttpGet("{id}")]
    public async Task<IActionResult> AccessFile(int id)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var attachment = await _db.ObligationAttachments
            .FindAsync(id);

        if (attachment == null)
            return NotFound();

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
            return Forbid();

        var tempAccessURL = new { Url = _fileStorage.GenerateAccessURL(attachment.S3ObjectKey) };

        return Ok(tempAccessURL);

    }

}
