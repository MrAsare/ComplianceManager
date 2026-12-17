using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web;
using System;
namespace ComplianceManager.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ObligationsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IFileStorageService _fileStorage;
    public ObligationsController(AppDbContext db,
        IFileStorageService fileStorage
    )
    {
        _db = db;
        _fileStorage = fileStorage;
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

        var obligation = new Obligation
        {
            Title = obligationDTO.Title,
            DueOn = obligationDTO.DueOn,
            OwnerId = ownerId,
        };


        _db.Obligations.Add(obligation);
        await _db.SaveChangesAsync();

        var uploadedKeys = new List<string>();

        try
        {
            foreach (var file in attachments)
            {
                var S3ObjectKey = $"obligations/{obligation.Id}/attachments/{Guid.NewGuid()}";

                if (file.Length == 0) continue;

                using var stream = file.OpenReadStream();

                uploadedKeys.Add(S3ObjectKey);

                await _fileStorage.UploadAsync(
                S3ObjectKey,
                stream,
                file.ContentType
                );

                _db.ObligationAttachments.Add(new ObligationAttachment
                {
                    ObligationId = obligation.Id,
                    OriginalFileName = Path.GetFileName(file.FileName),
                    S3ObjectKey = S3ObjectKey
                });
            }

            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = obligation.Id }, obligation);
        }
        catch (Exception ex)
        {
            foreach (var key in uploadedKeys)
            {
                try
                {
                    await _fileStorage.DeleteAsync(key);
                }
                catch (Exception cleanupException)
                {
                    Console.WriteLine(ex);
                    Console.WriteLine(cleanupException);
                    return StatusCode(500, "Failed to delete uploaded attachments after upload failure");
                }
            }
            return StatusCode(500, "Failed to upload attachments.");
        }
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

        var uploadedKeys = new List<string>();

        try
        {
            foreach (var file in attachments)
            {

                var S3ObjectKey = $"obligations/{obligation.Id}/attachments/{Guid.NewGuid()}";

                if (file.Length == 0) continue;

                using var stream = file.OpenReadStream();

                uploadedKeys.Add(S3ObjectKey);

                await _fileStorage.UploadAsync(
                S3ObjectKey,
                stream,
                file.ContentType
                );

                if (file.Length == 0) continue;
                _db.ObligationAttachments.Add(new ObligationAttachment
                {
                    ObligationId = obligation.Id,
                    OriginalFileName = Path.GetFileName(file.FileName),
                    S3ObjectKey = S3ObjectKey
                });
            }
        }
        catch (Exception ex)
        {
            foreach (var key in uploadedKeys)
            {
                try
                {
                    await _fileStorage.DeleteAsync(key);
                }
                catch (Exception cleanupException)
                {
                    Console.WriteLine(ex);
                    Console.WriteLine(cleanupException);
                    return StatusCode(500, "Failed to delete uploaded attachments after upload failure");
                }
            }
            return StatusCode(500, "Failed to upload attachments.");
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

        foreach (var attachment in obligation.Attachments)
        {
            await _fileStorage.DeleteAsync(attachment.S3ObjectKey);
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
