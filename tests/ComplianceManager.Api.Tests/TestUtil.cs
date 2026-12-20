namespace ComplianceManager.Api.Tests;

using System.Data;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using ComplianceManager.Api.Controllers;
using ComplianceManager.Api.Data;
using ComplianceManager.Api.Enums;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public class TestUtil
{
    public static string user1ID = "user-1";
    public static string user2ID = "user-2";

    public static async Task<AppDbContext> CreateDatabase()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new AppDbContext(options);
        await db.Database.EnsureCreatedAsync();

        return db;
    }


    public static IFormFile MakeFile(string fileName = "evidence.pdf", string content = "fake file bytes")
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "attachments", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/octet-stream",
        };
    }


    public static Obligation CreateUser1Obligation()
    {

        var createObligationDto = new CreateObligationDto
        {
            Title = "User 1 obligation",
            DueOn = DateOnly.FromDateTime(DateTime.Today)
        };

        return new Obligation(createObligationDto, user1ID);

    }
    public static Obligation CreateUser2Obligation()
    {
        var createDto = new CreateObligationDto
        {
            Title = "User 2 obligation",
            DueOn = DateOnly.FromDateTime(DateTime.Today)
        };

        return new Obligation(createDto, user2ID);
    }

    public static RecurringObligation CreateUser1RecurringObligation()
    {

        var createDto = new CreateRecurringObligationDTO
        {
            Title = "User 1 obligation recurring",
            DueOn = DateOnly.FromDateTime(DateTime.Today),
            RecurrenceFrequency = RecurrenceFrequency.Monthly,
        };

        var recurring = new RecurringObligation(createDto, user1ID);
        recurring.IsActive = false;

        return recurring;
    }
    public static RecurringObligation CreateUser2RecurringObligation()
    {
        var createDto = new CreateRecurringObligationDTO
        {
            Title = "User 2 obligation recurring",
            DueOn = DateOnly.FromDateTime(DateTime.Today),
            RecurrenceFrequency = RecurrenceFrequency.Quarterly,
        };

        var recurring = new RecurringObligation(createDto, user2ID);
        recurring.IsActive = true;

        return recurring;
    }

    public static T createAuthenticatedUserForController<T>(T controller, string userId, bool includeObjectId = true)
    where T : ControllerBase
    {

        var user = new ClaimsPrincipal(
            new ClaimsIdentity(
                includeObjectId ? new[] { new Claim("oid", userId) } : [],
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



}
