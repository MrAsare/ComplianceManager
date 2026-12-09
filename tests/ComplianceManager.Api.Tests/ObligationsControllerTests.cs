using System.Data;
using System.Security.Claims;
using ComplianceManager.Api.Controllers;
using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ComplianceManager.Api.Tests;




public class ObligationsControllerTests
{
    private static string user1ID = "user-1";
    private static string user2ID = "user-2";

    private static Obligation CreateUser1Obligation() => new()
    {
        Title = "User 1 obligation",
        DueOn = DateTime.Today,
        OwnerId = user1ID,
    };
    private static Obligation CreateUser2Obligation() => new()
    {
        Title = "User 2 obligation",
        DueOn = DateTime.Today,
        OwnerId = user2ID,
    };


    private async Task<(SqliteConnection Connection, AppDbContext Db)> CreateDatabase()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        return (connection, db);
    }

    private ObligationsController CreateAuthenticatedUser(AppDbContext db, string userId, bool includeObjectId = true)
    {
        var controller = new ObligationsController(db);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                includeObjectId ? new[] { new Claim("oid", userId) } : [] ,
                "Test"
            )
        );

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = user
            }
        };

        return controller;
    }

    [Fact]
    public async Task GetAll_ReturnsOnlyCurrentUsersObligations()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();
        var user2Obligation = CreateUser2Obligation();

        db.Obligations.AddRange(user1Obligation, user2Obligation);

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUser(db,user1Obligation.OwnerId);

        var result = await controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);

        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(
            okResult.Value
        );

        var returnedObligation = Assert.Single(obligations);

        Assert.Equal("User 1 obligation", returnedObligation.Title);
        Assert.Equal("user-1", returnedObligation.OwnerId);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundForAnotherUsersObligation(){
        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();
        var user2Obligation = CreateUser2Obligation();

        db.Obligations.AddRange(user1Obligation, user2Obligation);


        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUser(db,user1Obligation.OwnerId);

        var result = await controller.GetById(user2Obligation.Id);

        Assert.IsType<NotFoundResult>(result);

    }

    [Fact]
    public async Task Delete_DeletesObligationAndAttachments(){
        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();
        
        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var attachment = new ObligationAttachment{
            ObligationId = user1Obligation.Id 
        };

        var attachment2 = new ObligationAttachment{
            ObligationId = user1Obligation.Id 
        };

        db.ObligationAttachments.AddRange(attachment,attachment2);

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUser(db,user1Obligation.OwnerId);
        var result = await controller.Delete(user1Obligation.Id);
        
        var check_attachment = await db.ObligationAttachments
        .Where(attachment => attachment.ObligationId == user1Obligation.Id)
        .CountAsync();

        Assert.Equal(0, check_attachment);

        var check_obligation = await db.Obligations
        .Where(obligation => obligation.Id == user1Obligation.Id)
        .CountAsync();
        Assert.Equal(0, check_obligation);

        Assert.IsType<NoContentResult>(result);

    }
    [Fact]
    public async Task GetAll_NoObligationsReturnsEmpty(){

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;


        db.Obligations.Add(CreateUser2Obligation());

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUser(db,user1ID);

        var result = await controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);

        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(
        okResult.Value
        );

        Assert.Empty(obligations);

    }

    [Fact]
    public async Task GetAll_NoObjectIDReturnsUnauthorised(){

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUser(db,user1ID,false);

        var result = await controller.GetAll();

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result);

    }

        [Fact]
    public async Task GetById_ReturnsUsersObligation(){

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var controller = CreateAuthenticatedUser(db,user1ID);

        var user1Obligation = CreateUser1Obligation();

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();


        var result = await controller.GetById(user1Obligation.Id);

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Obligation>(ok.Value);
        Assert.Equal(user1Obligation.Id, returned.Id);
        Assert.Equal(user1Obligation.Title, returned.Title);
        Assert.Equal(user1ID, returned.OwnerId);
        Assert.Equal(user1Obligation.DueOn, returned.DueOn);

    }


}