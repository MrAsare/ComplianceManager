

using ComplianceManager.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;


[Authorize]
[ApiController]
[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
public class ActivityHistoryController : ControllerBase
{
    private readonly AppDbContext _db;

    public ActivityHistoryController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("{entityType}/{entityId}")]
    public async Task<IActionResult> GetActivityHistory(
        string entityType,
        int entityId)
    {

        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine(entityType);
        Console.WriteLine(entityId);
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        Console.WriteLine("/////////////////////////////////////////////");
        var ownerId = User.GetObjectId();

        if (ownerId is null)
            return Unauthorized();

        var activityHistory = await _db.ActivityHistory
            .Where(activity => (activity.EntityId == entityId)
            && activity.EntityType == entityType)
            .ToListAsync();

        return Ok(activityHistory);
    }
}

