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
    [Fact]
    public async Task GetAll_ReturnsOnlyCurrentUsersObligations()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Obligations.AddRange(
            new Obligation
            {
                Title = "User 1 obligation",
                DueOn = DateTime.Today,
                OwnerId = "user-1"
            },
            new Obligation
            {
                Title = "User 2 obligation",
                DueOn = DateTime.Today,
                OwnerId = "user-2"
            }
        );

        await db.SaveChangesAsync();

        var controller = new ObligationsController(db);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim("oid", "user-1") },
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
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var user1Obligation = new Obligation
        {
            Title = "User 1 obligation",
            DueOn = DateTime.Today,
            OwnerId = "user-1"
        };

        var user2Obligation = new Obligation
        {
            Title = "User 2 obligation",
            DueOn = DateTime.Today,
            OwnerId = "user-2"
        };

        db.Obligations.AddRange(user1Obligation, user2Obligation);


        await db.SaveChangesAsync();
        var controller = new ObligationsController(db);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim("oid", user1Obligation.OwnerId) },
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

        var result = await controller.GetById(user2Obligation.Id);

        Assert.IsType<NotFoundResult>(result);

    }

        [Fact]
    public async Task Delete_DeletesObligationAndAttachment(){
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var user1Obligation = new Obligation
        {
            Title = "User 1 obligation",
            DueOn = DateTime.Today,
            OwnerId = "user-1"
        };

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

        var controller = new ObligationsController(db);

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim("oid", user1Obligation.OwnerId) },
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

}