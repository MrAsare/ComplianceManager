using ComplianceManager.Api.Data;

namespace ComplianceManager.Api.Tests;

public class ActivityControllerTests : IAsyncLifetime
{
    private AppDbContext _db = null!;

    private ActivityHistoryController _activityController = null!;

    public async Task InitializeAsync()
    {
        _db = await TestUtil.CreateDatabase();
        _activityController = new ActivityHistoryController(_db);

    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
    }


}
