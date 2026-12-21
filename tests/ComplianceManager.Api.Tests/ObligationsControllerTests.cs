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
using Xunit.Sdk;

namespace ComplianceManager.Api.Tests;

public class ObligationsControllerTests : IAsyncLifetime
{

    private IFileStorageService _fileStorage = null!;
    private AppDbContext _db = null!;
    private IAttachmentService _attachmentService = null!;
    private ObligationsController _obligationController = null!;
    private RecurringObligationsController _recurringController = null!;
    private AttachmentsController _attachmentController = null!;


    public async Task InitializeAsync()
    {
        _db = await TestUtil.CreateDatabase();
        _fileStorage = new FakeFileStorageService();
        _attachmentService = new AttachmentService(_db, _fileStorage);
        _obligationController = new ObligationsController(_db, _attachmentService);
    }
    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
    }

    [Fact]
    public async Task GetAll_ReturnsOnlyCurrentUsersObligations()
    {

        var user1Obligation = TestUtil.CreateUser1Obligation();
        var user2Obligation = TestUtil.CreateUser2Obligation();
        _db.Obligations.AddRange(user1Obligation, user2Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, user1Obligation.OwnerId);

        var result = await controller.GetAll(new ObligationFilterDTO());
        var okResult = Assert.IsType<OkObjectResult>(result);
        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(
            okResult.Value
        );
        var returnedObligation = Assert.Single(obligations);

        Assert.Equal(user1Obligation.Title, returnedObligation.Title);
        Assert.Equal(TestUtil.user1ID, returnedObligation.OwnerId);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundForAnotherUsersObligation()
    {

        var user1Obligation = TestUtil.CreateUser1Obligation();
        var user2Obligation = TestUtil.CreateUser2Obligation();
        _db.Obligations.AddRange(user1Obligation, user2Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, user1Obligation.OwnerId);

        var result = await controller.GetById(user2Obligation.Id);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_DeletesObligationAndAttachments()
    {

        var user1Obligation = TestUtil.CreateUser1Obligation();
        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();
        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, user1Obligation.OwnerId);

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
    public async Task Get_AllFoundSearchQueryFilters()
    {
        var user1Obligation = TestUtil.CreateUser1Obligation();
        user1Obligation.DueOn = DateOnly.FromDateTime(DateTime.Now.AddDays(-10));


        var user2Obligation = TestUtil.CreateUser2Obligation();
        _db.Obligations.AddRange(user1Obligation, user2Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

        var obligationFilters = new ObligationFilterDTO()
        {
            Search = user1Obligation.Title.Substring(0, 7),
            isComplete = false,
            hasAttachments = true,
            isOverdue = true
        };

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };
        _db.ObligationAttachments.Add(attachment);
        await _db.SaveChangesAsync();


        var result = await controller.GetAll(obligationFilters);
        var okResult = Assert.IsType<OkObjectResult>(result);
        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(okResult.Value);
        Assert.Single(obligations);
    }

    [Fact]
    public async Task Get_AllNotFoundSearchQueryFilters()
    {
        var user1Obligation = TestUtil.CreateUser1Obligation();
        user1Obligation.DueOn = DateOnly.FromDateTime(DateTime.Now.AddDays(10));


        var user2Obligation = TestUtil.CreateUser2Obligation();
        _db.Obligations.AddRange(user1Obligation, user2Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

        var obligationFilters = new ObligationFilterDTO()
        {
            Search = user1Obligation.Title.Substring(0, 7),
            isComplete = false,
            hasAttachments = true,
            isOverdue = false
        };

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };
        _db.ObligationAttachments.Add(attachment);
        await _db.SaveChangesAsync();


        var result = await controller.GetAll(obligationFilters);
        var okResult = Assert.IsType<OkObjectResult>(result);
        var obligations = Assert.IsAssignableFrom<IEnumerable<Obligation>>(okResult.Value);
        Assert.Empty(obligations);
    }


    [Fact]
    public async Task GetAll_NoObligationsReturnsEmpty()
    {

        _db.Obligations.Add(TestUtil.CreateUser2Obligation());
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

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


        var user1Obligation = TestUtil.CreateUser1Obligation();
        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

        var result = await controller.GetById(user1Obligation.Id);
        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Obligation>(ok.Value);
        Assert.Equal(user1Obligation.Id, returned.Id);
        Assert.Equal(user1Obligation.Title, returned.Title);
        Assert.Equal(TestUtil.user1ID, returned.OwnerId);
        Assert.Equal(user1Obligation.DueOn, returned.DueOn);

    }

    [Fact]
    public async Task GetById_NotFoundForNonExistentID()
    {
        var user1Obligation = TestUtil.CreateUser1Obligation();
        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

        var result = await controller.GetById(user1Obligation.Id + 1);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_CreateValidUserAndAttachments()
    {

        var user1Obligation = TestUtil.CreateUser1Obligation();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

        CreateObligationDto dto = new CreateObligationDto();
        dto.Title = user1Obligation.Title;
        dto.DueOn = user1Obligation.DueOn;

        var files = new List<IFormFile>
        {
            TestUtil.MakeFile("a.pdf"),
            TestUtil.MakeFile("b.pdf", "other content"),
        };

        var createObligation = await controller.Create(dto, files);
        await _db.SaveChangesAsync();

        var createdResult = Assert.IsType<CreatedAtActionResult>(createObligation);
        var savedObligation = Assert.IsType<Obligation>(createdResult.Value);
        Assert.Equal(TestUtil.user1ID, savedObligation.OwnerId);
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

        var user1Obligation = TestUtil.CreateUser1Obligation();
        var user2Obligation = TestUtil.CreateUser2Obligation();

        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;

        UpdateObligationDto updateDto = new UpdateObligationDto();
        updateDto.Title = user2Obligation.Title;
        updateDto.DueOn = user2Obligation.DueOn;
        updateDto.IsComplete = user2Obligation.IsComplete;

        var files = new List<IFormFile>
        {
            TestUtil.MakeFile("a.pdf"),
            TestUtil.MakeFile("b.pdf", "other content"),
        };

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

        Assert.Equal(3, attachments.Count);
        Assert.Contains(attachments, a => a.OriginalFileName == "a.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "b.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "originalName");
        Assert.Equal(updateDto.Title, updated.Title);
        Assert.Equal(updateDto.DueOn, updated.DueOn);
        Assert.Equal(TestUtil.user1ID, updated.OwnerId);
        Assert.Equal(updateDto.IsComplete, updated.IsComplete);
        var createdResult = Assert.IsType<NoContentResult>(updateObligation);
    }

    [Fact]
    public async Task Update_AnotherUsersObligationUnchanged()
    {

        var user1Obligation = TestUtil.CreateUser1Obligation();
        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user2ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;

        UpdateObligationDto updateDto = new UpdateObligationDto();
        updateDto.Title = "new title";
        updateDto.DueOn = DateOnly.FromDateTime(DateTime.Today.AddDays(10));

        var files = new List<IFormFile>
        {
            TestUtil.MakeFile("a.pdf"),
            TestUtil.MakeFile("b.pdf", "other content"),
        };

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


        var user1Obligation = TestUtil.CreateUser1Obligation();
        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user1ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;

        UpdateObligationDto updateDto = new UpdateObligationDto();
        updateDto.Title = "new title";
        updateDto.DueOn = DateOnly.FromDateTime(DateTime.Today.AddDays(10));

        var files = new List<IFormFile>
        {
            TestUtil.MakeFile("a.pdf"),
        };

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id,
            OriginalFileName = "originalName"
        };

        _db.ObligationAttachments.Add(attachment);
        await _db.SaveChangesAsync();

        var updateObligation = await controller.Update(user1Obligation.Id + 1, updateDto, files);

        Assert.IsType<NotFoundResult>(updateObligation);

    }

    [Fact]
    public async Task Delete_AnotherUsersObligationUnchanged()
    {

        var user1Obligation = TestUtil.CreateUser1Obligation();
        _db.Obligations.Add(user1Obligation);
        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_obligationController, TestUtil.user2ID);

        CreateObligationDto createDto = new CreateObligationDto();
        createDto.Title = user1Obligation.Title;
        createDto.DueOn = user1Obligation.DueOn;

        var files = new List<IFormFile>
        {
            TestUtil.MakeFile("a.pdf"),
            TestUtil.MakeFile("b.pdf", "other content"),
        };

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

}
