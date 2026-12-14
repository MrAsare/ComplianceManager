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
public class AttachmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AttachmentsController(AppDbContext db) => _db = db;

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

        _db.ObligationAttachments.Remove(attachment);
        await _db.SaveChangesAsync();

        return NoContent();

    }

}
