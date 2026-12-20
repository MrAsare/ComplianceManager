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
using Microsoft.Identity.Client;

namespace ComplianceManager.Api.Tests;

public class ObligationsControllerTests : IAsyncLifetime
{
    private static string user1ID = "user-1";
    private static string user2ID = "user-2";

    private IFileStorageService _fileStorage = null!;

    private AppDbContext _db = null!;
    private IAttachmentService _attachmentService = null!;
    public async Task InitializeAsync()
    {
        _db = await CreateDatabase();
        _fileStorage = new FakeFileStorageService();
        _attachmentService = new AttachmentService(_db, _fileStorage);

    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
    }

    private async Task<AppDbContext> CreateDatabase()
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


    static IFormFile MakeFile(string fileName = "evidence.pdf", string content = "fake file bytes")
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "attachments", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/octet-stream",
        };
    }


    private static Obligation CreateUser1Obligation()
    {

        var createObligationDto = new CreateObligationDto
        {
            Title = "User 1 obligation",
            DueOn = DateOnly.FromDateTime(DateTime.Today)
        };

        return new Obligation(createObligationDto, user1ID);

    }
    private static Obligation CreateUser2Obligation()
    {
        var createDto = new CreateObligationDto
        {
            Title = "User 2 obligation",
            DueOn = DateOnly.FromDateTime(DateTime.Today)
        };

        return new Obligation(createDto, user2ID);
    }

    private static RecurringObligation CreateUser1RecurringObligation()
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
    private static RecurringObligation CreateUser2RecurringObligation()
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

    private ObligationsController CreateAuthenticatedUserForObligations(AppDbContext db, string userId, bool includeObjectId = true)
    {

        var controller = new ObligationsController(db, _attachmentService);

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
        var controller = new RecurringObligationsController(db, _attachmentService);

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
        var controller = new AttachmentsController(db, _fileStorage);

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


        var user1Obligation = CreateUser1Obligation();
        var user2Obligation = CreateUser2Obligation();

        _db.Obligations.AddRange(user1Obligation, user2Obligation);

        await _db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(_db, user1Obligation.OwnerId);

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

        var user1Obligation = CreateUser1Obligation();
        var user2Obligation = CreateUser2Obligation();

        _db.Obligations.AddRange(user1Obligation, user2Obligation);

        await _db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(_db, user1Obligation.OwnerId);

        var result = await controller.GetById(user2Obligation.Id);

        Assert.IsType<NotFoundResult>(result);

    }

    [Fact]
    public async Task Delete_DeletesObligationAndAttachments()
    {

        var user1Obligation = CreateUser1Obligation();

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };

        var attachment2 = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };

        _db.ObligationAttachments.AddRange(attachment, attachment2);

        await _db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(_db, user1Obligation.OwnerId);
        var result = await controller.Delete(user1Obligation.Id);
        await _db.SaveChangesAsync();
        var check_attachment = await _db.ObligationAttachments
        .Where(attachment => attachment.ObligationId == user1Obligation.Id)
        .CountAsync();

        Assert.Equal(0, check_attachment);

        var check_obligation = await _db.Obligations
        .Where(obligation => obligation.Id == user1Obligation.Id)
        .CountAsync();
        Assert.Equal(0, check_obligation);

        Assert.IsType<NoContentResult>(result);

    }
    [Fact]
    public async Task GetAll_NoObligationsReturnsEmpty()
    {

        _db.Obligations.Add(CreateUser2Obligation());

        await _db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForObligations(_db, user1ID);

        var result = await controller.GetAll(new ObligationFilterDTO());

        var okResult = Assert.IsType<OkObjectResult>(result);

        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(
        okResult.Value
        );

        Assert.Empty(obligations);

    }

    // [Fact]
    // public async Task GetAll_NoObjectIDReturnsUnauthorised()
    // {


    //     var controller = CreateAuthenticatedUserForObligations(db, user1ID, false);

    //     var result = await controller.GetAll(new ObligationFilterDTO());

    //     var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result);

    // }

    [Fact]
    public async Task GetById_ReturnsUsersObligation()
    {

        var controller = CreateAuthenticatedUserForObligations(_db, user1ID);

        var user1Obligation = CreateUser1Obligation();

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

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

        var controller = CreateAuthenticatedUserForObligations(_db, user1ID);

        var user1Obligation = CreateUser1Obligation();

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var result = await controller.GetById(user1Obligation.Id + 1);

        var notFound = Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_CreateValidUserAndAttachments()
    {

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(_db, user1ID);

        CreateObligationDto dto = new CreateObligationDto();
        dto.Title = user1Obligation.Title;
        dto.DueOn = user1Obligation.DueOn;

        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        var createObligation = await controller.Create(dto, files);

        Console.WriteLine(createObligation);

        await _db.SaveChangesAsync();

        var createdResult = Assert.IsType<CreatedAtActionResult>(createObligation);
        var savedObligation = Assert.IsType<Obligation>(createdResult.Value);
        Assert.Equal(user1ID, savedObligation.OwnerId);

        Assert.Equal(nameof(ObligationsController.GetById), createdResult.ActionName);
        Assert.Equal(savedObligation.Id, createdResult.RouteValues?["id"]);

        var matchingAttachments = await _db.ObligationAttachments.ToListAsync();

        Assert.Equal(files.Count(), matchingAttachments.Count());

        var firstFile = matchingAttachments.FirstOrDefault();

        Assert.IsType<ObligationAttachment>(firstFile);
        Assert.Equal("a.pdf", firstFile.OriginalFileName);
        Assert.Equal(savedObligation.Id, firstFile.ObligationId);

    }

    [Fact]
    public async Task Update_NoContentSuccessfulUpdate()
    {

        var user1Obligation = CreateUser1Obligation();
        var user2Obligation = CreateUser2Obligation();

        var controller = CreateAuthenticatedUserForObligations(_db, user1ID);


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

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        _db.ObligationAttachments.Add(attachment);

        await _db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id, updateDto, files);

        var updated = await _db.Obligations
            .AsNoTracking()
            .SingleAsync(o => o.Id == user1Obligation.Id);

        var attachments = await _db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.ObligationId == user1Obligation.Id)
            .ToListAsync();

        // Update adds new files; it does not remove existing attachments → 1 original + 2 uploaded = 3.
        Assert.Equal(3, attachments.Count);
        Assert.Contains(attachments, a => a.OriginalFileName == "a.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "b.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "originalName");

        Assert.Equal(updateDto.Title, updated.Title);
        Assert.Equal(updateDto.DueOn, updated.DueOn);
        Assert.Equal(user1ID, updated.OwnerId);
        Assert.Equal(updateDto.IsComplete, updated.IsComplete);

        var createdResult = Assert.IsType<NoContentResult>(updateObligation);

    }

    [Fact]
    public async Task Update_AnotherUsersObligationUnchanged()
    {

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(_db, user2ID);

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

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        _db.ObligationAttachments.Add(attachment);

        await _db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id, updateDto, files);

        Assert.IsType<NotFoundResult>(updateObligation);

        var updated = await _db.Obligations.AsNoTracking().SingleAsync(origObligation => origObligation.Id == user1Obligation.Id);


        var attachments = await _db.ObligationAttachments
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


        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(_db, user1ID);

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

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        _db.ObligationAttachments.Add(attachment);

        await _db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id + 1, updateDto, files);

        var attachments = await _db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.ObligationId == user1Obligation.Id)
            .ToListAsync();

        Assert.IsType<NotFoundResult>(updateObligation);

    }

    [Fact]
    public async Task Delete_AnotherUsersObligationUnchanged()
    {

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(_db, user2ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;


        var files = new List<IFormFile>
        {
            MakeFile("a.pdf"),
            MakeFile("b.pdf", "other content"),
        };

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        _db.ObligationAttachments.Add(attachment);

        await _db.SaveChangesAsync();

        var updateObligation = await controller.Delete(user1Obligation.Id);

        Assert.IsType<NotFoundResult>(updateObligation);

        var updated = await _db.Obligations.AsNoTracking().SingleAsync(origObligation => origObligation.Id == user1Obligation.Id);

        var attachments = await _db.ObligationAttachments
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

        var user1Obligation = CreateUser1Obligation();

        var controller = CreateAuthenticatedUserForObligations(_db, user1ID);

        UpdateObligationDto updateDto = new UpdateObligationDto();
        updateDto.IsComplete = true;

        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();

        var patchObligation = await controller.Update(user1Obligation.Id, updateDto, []);

        Assert.IsType<NoContentResult>(patchObligation);

        var updatedObligation = await _db.Obligations
            .FirstAsync(o => o.Id == user1Obligation.Id);

        Assert.True(updatedObligation.IsComplete);

    }

    [Fact]
    public async Task Create_CreateRecurringValidUserAndAttachments()
    {

        var user1Obligation = CreateUser1RecurringObligation();

        var controller = CreateAuthenticatedUserForRecurringObligations(_db, user1ID);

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

        await _db.SaveChangesAsync();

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

        var matchingAttachments = await _db.ObligationAttachments.ToListAsync();

        Assert.Equal(files.Count(), matchingAttachments.Count());

        var firstFile = matchingAttachments.FirstOrDefault();
        Assert.IsType<ObligationAttachment>(firstFile);
        Assert.Equal("a.pdf", firstFile.OriginalFileName);
        Assert.Equal(savedObligation.Id, firstFile.RecurringObligationId);

    }

    [Fact]
    public async Task Update_NoContentSuccessfulUpdateRecurring()
    {

        var user1Obligation = CreateUser1RecurringObligation();
        var user2Obligation = CreateUser2RecurringObligation();

        var controller = CreateAuthenticatedUserForRecurringObligations(_db, user1ID);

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

        _db.RecurringObligations.Add(user1Obligation);

        await _db.SaveChangesAsync();


        var attachment = new ObligationAttachment
        {
            RecurringObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        _db.ObligationAttachments.Add(attachment);

        await _db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id, updateDto, files);

        var updated = await _db.RecurringObligations
            .AsNoTracking()
            .SingleAsync(o => o.Id == user1Obligation.Id);

        var attachments = await _db.ObligationAttachments
            .AsNoTracking()
            .Where(a => a.RecurringObligationId == user1Obligation.Id)
            .ToListAsync();

        // RecurringObligationsController.Update appends attachments; existing "originalName" row remains.
        Assert.Equal(3, attachments.Count);
        Assert.Contains(attachments, a => a.OriginalFileName == "a.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "b.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "originalName");

        Assert.Equal(updateDto.Title, updated.Title);
        Assert.Equal(updateDto.DueOn, updated.DueOn);
        Assert.Equal(user1ID, updated.OwnerId);

        var createdResult = Assert.IsType<NoContentResult>(updateObligation);

    }

    [Fact]
    public async Task Delete_DeletesAttachment()
    {

        var user1Obligation = CreateUser1Obligation();

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };

        _db.ObligationAttachments.AddRange(attachment);

        await _db.SaveChangesAsync();

        var controller = CreateAuthenticatedUserForAttachments(_db, user1Obligation.OwnerId);

        var result = await controller.Delete(attachment.Id);

        Assert.IsType<NoContentResult>(result);

        Assert.Empty(_db.ObligationAttachments);

    }


}
