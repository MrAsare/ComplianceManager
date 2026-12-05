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
        .ToListAsync();
    return Ok(obligations);
}
        
    //Later - Replace Obligation with ObligationDTO to prevent users from overriding object fields
    [HttpPost]
    public async Task<IActionResult> Create(Obligation obligation)
    {
        var ownerId  = User.GetObjectId();
        if (ownerId is null) return Unauthorized();

        obligation.OwnerId = ownerId;

        _db.Obligations.Add(obligation);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = obligation.Id }, obligation);
    }
}