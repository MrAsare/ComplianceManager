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
public class ObligationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ObligationsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? isComplete,
        [FromQuery] DateTime? dueBefore
        )
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var query = _db.Obligations
            .Where(obligation => obligation.OwnerId == ownerId);

        if (isComplete.HasValue)
        {
            query = query.Where(o => o.IsComplete == isComplete.Value);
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

        var obligation = new Obligation
        {
            Title = obligationDTO.Title,
            DueOn = obligationDTO.DueOn,
            OwnerId = ownerId,
        };


        _db.Obligations.Add(obligation);
        await _db.SaveChangesAsync();

        foreach (var file in attachments)
        {
            if (file.Length == 0) continue;
            _db.ObligationAttachments.Add(new ObligationAttachment
            {
                ObligationId = obligation.Id,
                OriginalFileName = Path.GetFileName(file.FileName)
            });
        }

        if (attachments is { Count: > 0 })
        {
            await _db.SaveChangesAsync();
        }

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

        obligation.Title = obligationDTO.Title;
        obligation.DueOn = obligationDTO.DueOn;
        obligation.IsComplete = obligationDTO.IsComplete;

        _db.ObligationAttachments.RemoveRange(obligation.Attachments);

        foreach (var file in attachments)
        {
            if (file.Length == 0) continue;
            _db.ObligationAttachments.Add(new ObligationAttachment
            {
                ObligationId = obligation.Id,
                OriginalFileName = Path.GetFileName(file.FileName)
            });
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
            .FirstOrDefaultAsync();

        if (obligation == null)
        {
            return NotFound();
        }

        _db.Obligations.Remove(obligation);
        await _db.SaveChangesAsync();
        return NoContent();

    }

    [HttpPatch("{id}/completion")]
    public async Task<IActionResult> MarkAsComplete(int id, [FromBody] UpdateObligationCompletionDto dto)
    {
        var ownerId = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        var obligation = await _db.Obligations
            .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
            .FirstOrDefaultAsync();


        if (obligation == null)
        {
            return NotFound();
        }

        obligation.IsComplete = dto.IsComplete;
        await _db.SaveChangesAsync();

        return NoContent();
    }

}
