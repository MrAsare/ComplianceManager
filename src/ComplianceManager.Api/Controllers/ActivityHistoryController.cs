

using System.Data.Common;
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
    private readonly ILogger<ActivityHistoryController> _logger;

    public ActivityHistoryController(AppDbContext db, ILogger<ActivityHistoryController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet("{entityType}/{entityId}")]
    public async Task<IActionResult> GetActivityHistory(
        string entityType,
        int entityId)
    {

        var ownerId = User.GetObjectId();

        if (ownerId is null)
        {
            _logger.LogWarning("Unauthorised attempt to retrieve activity history");
            return Unauthorized();
        }

        _logger.LogInformation(
            "Retrieving activity history for {EntityType} {EntityId}",
            entityType,
            entityId);

        var activityHistory = await _db.ActivityHistory
            .Where(activity => (activity.EntityId == entityId)
            && activity.EntityType == entityType)
            .ToListAsync();

        return Ok(activityHistory);
    }
}

