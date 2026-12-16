using System.Data;
using System.Security.Claims;
using System.Text;
using ComplianceManager.Api.Controllers;
using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ComplianceManager.Api.Tests;

public class ObligationsControllerTests
{
    private static string user1ID = "user-1";
    private static string user2ID = "user-2";


    static IFormFile MakeFile(string fileName = "evidence.pdf", string content = "fake file bytes")
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "attachments", fileName);
    }


    private static Obligation CreateUser1Obligation() => new()
    {
        Title = "User 1 obligation",
        DueOn = DateOnly.FromDateTime(DateTime.Today),
        OwnerId = user1ID,
        IsComplete = true,
    };
    private static Obligation CreateUser2Obligation() => new()
    {
        Title = "User 2 obligation",
        DueOn = DateOnly.FromDateTime(DateTime.Today),
        OwnerId = user2ID,
        IsComplete = true,
    };

    private static RecurringObligation CreateUser1RecurringObligation() => new()
    {
        Title = "User 1 obligation recurring",
        DueOn = DateOnly.FromDateTime(DateTime.Today),
        OwnerId = user1ID,
        RecurrenceFrequency = Enums.RecurrenceFrequency.Monthly,
        IsActive = false
    };
    private static RecurringObligation CreateUser2RecurringObligation() => new()
    {
        Title = "User 2 obligation recurring",
        DueOn = DateOnly.FromDateTime(DateTime.Today),
        OwnerId = user2ID,
        RecurrenceFrequency = Enums.RecurrenceFrequency.Quarterly,
        IsActive = true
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

    private ObligationsController CreateAuthenticatedUserForObligations(AppDbContext db, string userId, bool includeObjectId = true)
    {
        var controller = new ObligationsController(db);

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

    private RecurringObligationsController CreateAuthenticatedUserForRecurringObligations(AppDbContext db, string userId, bool includeObjectId = true)
    {
        var controller = new RecurringObligationsController(db);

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

    private AttachmentsController CreateAuthenticatedUserForAttachments(AppDbContext db, string userId, bool includeObjectId = true)
    {
        var controller = new AttachmentsController(db);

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

        var controller = CreateAuthenticatedUserForObligations(db, user1Obligation.OwnerId);

        var result = await controller.GetAll(new ObligationFilterDTO());

        var okResult = Assert.IsType<OkObjectResult>(result);

        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(
            okResult.Value
        );

        var returnedObligation = Assert.Single(obligations);

        Assert.Equal(user1Obligation.Title, returnedObligation.Title);
        Assert.Equal(user1ID, returnedObligation.OwnerId);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundForAnotherUsersObligation()
    {
        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();
        var user2Obligation = CreateUser2Obligation();

        db.Obligations.AddRange(user1Obligation, user2Obligation);

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(db, user1Obligation.OwnerId);

        var result = await controller.GetById(user2Obligation.Id);

        Assert.IsType<NotFoundResult>(result);

    }

    [Fact]
    public async Task Delete_DeletesObligationAndAttachments()
    {
        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };

        var attachment2 = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };

        db.ObligationAttachments.AddRange(attachment, attachment2);

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(db, user1Obligation.OwnerId);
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
    public async Task GetAll_NoObligationsReturnsEmpty()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;


        db.Obligations.Add(CreateUser2Obligation());

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(db, user1ID);

        var result = await controller.GetAll(new ObligationFilterDTO());

        var okResult = Assert.IsType<OkObjectResult>(result);

        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(
        okResult.Value
        );

        Assert.Empty(obligations);

    }

    [Fact]
    public async Task GetAll_NoObjectIDReturnsUnauthorised()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(db, user1ID, false);

        var result = await controller.GetAll(new ObligationFilterDTO());

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result);

    }

    [Fact]
    public async Task GetById_ReturnsUsersObligation()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var controller = CreateAuthenticatedUserForObligations(db, user1ID);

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

    [Fact]
    public async Task GetById_NotFoundForNonExistentID()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var controller = CreateAuthenticatedUserForObligations(db, user1ID);

        var user1Obligation = CreateUser1Obligation();

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var result = await controller.GetById(user1Obligation.Id + 1);

        var notFound = Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_CreateValidUserAndAttachments()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(db, user1ID);

        CreateObligationDto dto = new CreateObligationDto();
        dto.Title = user1Obligation.Title;
        dto.DueOn = user1Obligation.DueOn;

        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        var createObligation = await controller.Create(dto, files);

        await db.SaveChangesAsync();

        var createdResult = Assert.IsType<CreatedAtActionResult>(createObligation);
        var savedObligation = Assert.IsType<Obligation>(createdResult.Value);
        Assert.Equal(user1ID, savedObligation.OwnerId);

        Assert.Equal(nameof(ObligationsController.GetById), createdResult.ActionName);
        Assert.Equal(savedObligation.Id, createdResult.RouteValues?["id"]);

        var matchingAttachments = await db.ObligationAttachments.ToListAsync();

        Assert.Equal(files.Count(), matchingAttachments.Count());

        var firstFile = matchingAttachments.FirstOrDefault();

        Assert.IsType<ObligationAttachment>(firstFile);
        Assert.Equal("a.pdf", firstFile.OriginalFileName);
        Assert.Equal(savedObligation.Id, firstFile.ObligationId);

    }

    [Fact]
    public async Task Update_NoContentSuccessfulUpdate()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();
        var user2Obligation = CreateUser2Obligation();

        var controller = CreateAuthenticatedUserForObligations(db, user1ID);


        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;

        UpdateObligationDto updateDto = new UpdateObligationDto();
        updateDto.Title = user2Obligation.Title;
        updateDto.DueOn = user2Obligation.DueOn;
        updateDto.IsComplete = user2Obligation.IsComplete;


        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        db.ObligationAttachments.Add(attachment);

        await db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id, updateDto, files);

        var updated = await db.Obligations
            .AsNoTracking()
            .SingleAsync(o => o.Id == user1Obligation.Id);

        var attachments = await db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.ObligationId == user1Obligation.Id)
            .ToListAsync();

        Assert.Equal(2, attachments.Count);
        Assert.Contains(attachments, a => a.OriginalFileName == "a.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "b.pdf");
        Assert.DoesNotContain(attachments, a => a.OriginalFileName == "originalName");

        Assert.Equal(updateDto.Title, updated.Title);
        Assert.Equal(updateDto.DueOn, updated.DueOn);
        Assert.Equal(user1ID, updated.OwnerId);
        Assert.Equal(updateDto.IsComplete, updated.IsComplete);

        var createdResult = Assert.IsType<NoContentResult>(updateObligation);

    }

    [Fact]
    public async Task Update_AnotherUsersObligationUnchanged()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(db, user2ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;

        UpdateObligationDto updateDto = new UpdateObligationDto();
        updateDto.Title = "new title";
        updateDto.DueOn = DateOnly.FromDateTime(DateTime.Today.AddDays(10));

        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        db.ObligationAttachments.Add(attachment);

        await db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id, updateDto, files);

        Assert.IsType<NotFoundResult>(updateObligation);

        var updated = await db.Obligations.AsNoTracking().SingleAsync(origObligation => origObligation.Id == user1Obligation.Id);


        var attachments = await db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.ObligationId == user1Obligation.Id)
            .ToListAsync();

        Assert.DoesNotContain(attachments, a => a.OriginalFileName == "a.pdf");
        Assert.DoesNotContain(attachments, a => a.OriginalFileName == "b.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "originalName");

        Assert.Equal(user1Obligation.Title, updated.Title);
        Assert.Equal(user1Obligation.DueOn, updated.DueOn);
        Assert.Equal(user1Obligation.Id, updated.Id);

    }

    [Fact]
    public async Task Update_NonExistenIdNotFound()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(db, user1ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;

        UpdateObligationDto updateDto = new UpdateObligationDto();
        updateDto.Title = "new title";
        updateDto.DueOn = DateOnly.FromDateTime(DateTime.Today.AddDays(10));

        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
        };

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        db.ObligationAttachments.Add(attachment);

        await db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id + 1, updateDto, files);

        var attachments = await db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.ObligationId == user1Obligation.Id)
            .ToListAsync();

        Assert.IsType<NotFoundResult>(updateObligation);

    }

    [Fact]
    public async Task Delete_AnotherUsersObligationUnchanged()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(db, user2ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;


        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        db.ObligationAttachments.Add(attachment);

        await db.SaveChangesAsync();

        var updateObligation = await controller.Delete(user1Obligation.Id);

        Assert.IsType<NotFoundResult>(updateObligation);

        var updated = await db.Obligations.AsNoTracking().SingleAsync(origObligation => origObligation.Id == user1Obligation.Id);

        var attachments = await db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.ObligationId == user1Obligation.Id)
            .ToListAsync();

        Assert.Contains(attachments, a => a.OriginalFileName == "originalName");

        Assert.Equal(user1Obligation.Title, updated.Title);
        Assert.Equal(user1Obligation.DueOn, updated.DueOn);
        Assert.Equal(user1Obligation.Id, updated.Id);

    }

    [Fact]
    public async Task Patch_CompletionStatusUpdate()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(db, user1ID);

        UpdateObligationCompletionDto updateDto = new UpdateObligationCompletionDto();
        updateDto.IsComplete = true;

        db.Obligations.Add(user1Obligation);
        await db.SaveChangesAsync();

        var patchObligation = await controller.MarkAsComplete(user1Obligation.Id, updateDto);

        Assert.IsType<NoContentResult>(patchObligation);

        var updatedObligation = await db.Obligations
            .FirstAsync(o => o.Id == user1Obligation.Id);

        Assert.True(updatedObligation.IsComplete);

    }

    [Fact]
    public async Task Create_CreateRecurringValidUserAndAttachments()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1RecurringObligation();

        var controller = CreateAuthenticatedUserForRecurringObligations(db, user1ID);

        CreateRecurringObligationDTO dto = new CreateRecurringObligationDTO();
        dto.Title = user1Obligation.Title;
        dto.DueOn = user1Obligation.DueOn;
        dto.RecurrenceFrequency = user1Obligation.RecurrenceFrequency;

        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        var createObligation = await controller.Create(dto, files);

        await db.SaveChangesAsync();

        var createdResult = Assert.IsType<CreatedAtActionResult>(createObligation);
        var savedObligation = Assert.IsType<RecurringObligation>(createdResult.Value);
        Assert.Equal(user1ID, savedObligation.OwnerId);

        var obligations = Assert.IsAssignableFrom<ICollection<Obligation>>(savedObligation.Obligations);
        Assert.NotEmpty(savedObligation.Obligations);
        var first = obligations.First();
        Assert.Empty(first.Attachments);
        Assert.Equal(savedObligation.DueOn, first.DueOn);
        Assert.False(first.IsComplete);
        Assert.Equal(savedObligation.Id, first.RecurringObligationId);
        Assert.Equal(savedObligation.Title, first.Title);

        Assert.Equal(nameof(RecurringObligationsController.GetById), createdResult.ActionName);
        Assert.Equal(savedObligation.Id, createdResult.RouteValues?["id"]);

        var matchingAttachments = await db.ObligationAttachments.ToListAsync();

        Assert.Equal(files.Count(), matchingAttachments.Count());

        var firstFile = matchingAttachments.FirstOrDefault();
        Assert.IsType<ObligationAttachment>(firstFile);
        Assert.Equal("a.pdf", firstFile.OriginalFileName);
        Assert.Equal(savedObligation.Id, firstFile.RecurringObligationId);

    }

    [Fact]
    public async Task Update_NoContentSuccessfulUpdateRecurring()
    {

        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1RecurringObligation();
        var user2Obligation = CreateUser2RecurringObligation();

        var controller = CreateAuthenticatedUserForRecurringObligations(db, user1ID);

        CreateRecurringObligationDTO createDto = new CreateRecurringObligationDTO();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;
        createDto.RecurrenceFrequency = user1Obligation.RecurrenceFrequency;

        UpdateRecurringObligationDTO updateDto = new UpdateRecurringObligationDTO();
        updateDto.Title = user2Obligation.Title;
        updateDto.DueOn = user2Obligation.DueOn;
        updateDto.RecurrenceFrequency = user2Obligation.RecurrenceFrequency;


        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        db.RecurringObligations.Add(user1Obligation);

        await db.SaveChangesAsync();


        var attachment = new ObligationAttachment
        {
            RecurringObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        db.ObligationAttachments.Add(attachment);

        await db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id, updateDto, files);

        var updated = await db.RecurringObligations
            .AsNoTracking()
            .SingleAsync(o => o.Id == user1Obligation.Id);

        var attachments = await db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.RecurringObligationId == user1Obligation.Id)
            .ToListAsync();

        Assert.Equal(2, attachments.Count);
        Assert.Contains(attachments, a => a.OriginalFileName == "a.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "b.pdf");
        Assert.DoesNotContain(attachments, a => a.OriginalFileName == "originalName");

        Assert.Equal(updateDto.Title, updated.Title);
        Assert.Equal(updateDto.DueOn, updated.DueOn);
        Assert.Equal(user1ID, updated.OwnerId);

        var createdResult = Assert.IsType<NoContentResult>(updateObligation);

    }

    [Fact]
    public async Task Delete_DeletesAttachment()
    {
        var (connection, db) = await CreateDatabase();
        await using var _ = connection;
        await using var _db = db;

        var user1Obligation = CreateUser1Obligation();

        db.Obligations.Add(user1Obligation);

        await db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };

        db.ObligationAttachments.AddRange(attachment);

        await db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForAttachments(db, user1Obligation.OwnerId);

        var result = await controller.Delete(attachment.Id);

        Assert.IsType<NoContentResult>(result);

        Assert.Empty(db.ObligationAttachments);

    }


}
