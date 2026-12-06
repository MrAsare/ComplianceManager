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
    public async Task<IActionResult> GetAll(){
    var ownerId  = User.GetObjectId();
    if (ownerId is null) return Unauthorized();

        var obligations = await _db.Obligations
        .Where(obligation => obligation.OwnerId == ownerId)
        .Include(obligation => obligation.Attachments)
        .ToListAsync();

    if (obligations is null)
        return NotFound();

    return Ok(obligations);
}

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {

    var ownerId  = User.GetObjectId();
    if (ownerId is null) return Unauthorized();

        Console.WriteLine(id);
        Console.WriteLine(id);
        Console.WriteLine(id);
        Console.WriteLine(id);

    var obligation = await _db.Obligations
        .Where(obligation => obligation.OwnerId == ownerId && obligation.Id == id)
        .Include(obligation => obligation.Attachments)
        .FirstOrDefaultAsync();

    if (obligation is null)
        return NotFound();

        return Ok(obligation);
    }

        
    //Later - Replace Obligation with ObligationDTO to prevent users from overriding object fields
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] Obligation obligation, [FromForm] List<IFormFile> attachments)
    {
        var ownerId  = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        obligation.OwnerId = ownerId;


        _db.Obligations.Add(obligation);
        await _db.SaveChangesAsync();

        foreach (var file in attachments)
        {
           if (file.Length == 0) continue;
            _db.ObligationAttachments.Add(new ObligationAttachment
            {
                ObligationId = obligation.Id,
                OriginalFileName = Path.GetFileName(file.FileName),
            });
        }

        if (attachments is { Count: > 0 })
        {
            await _db.SaveChangesAsync();
        }
        
        return CreatedAtAction(nameof(GetAll), new { id = obligation.Id }, obligation);
    }
}