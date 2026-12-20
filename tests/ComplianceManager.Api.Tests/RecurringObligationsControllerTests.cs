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
using Xunit.Sdk;

namespace ComplianceManager.Api.Tests;

public class RecurringObligationsControllerTests : IAsyncLifetime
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
        _recurringController = new RecurringObligationsController(_db, _attachmentService);

    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
    }


    [Fact]
    public async Task Create_CreateRecurringValidUserAndAttachments()
    {

        var user1Obligation = TestUtil.CreateUser1RecurringObligation();

        var controller = TestUtil.createAuthenticatedUserForController(_recurringController, TestUtil.user1ID);

        CreateRecurringObligationDTO dto = new CreateRecurringObligationDTO();
        dto.Title = user1Obligation.Title;
        dto.DueOn = user1Obligation.DueOn;
        dto.RecurrenceFrequency = user1Obligation.RecurrenceFrequency;

        var files = new List<IFormFile>
        {
            TestUtil.MakeFile("a.pdf"),
            TestUtil.MakeFile("b.pdf", "other content"),
        };

        var createObligation = await controller.Create(dto, files);
        await _db.SaveChangesAsync();

        var createdResult = Assert.IsType<CreatedAtActionResult>(createObligation);
        var savedObligation = Assert.IsType<RecurringObligation>(createdResult.Value);
        Assert.Equal(TestUtil.user1ID, savedObligation.OwnerId);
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

        var user1Obligation = TestUtil.CreateUser1RecurringObligation();
        var user2Obligation = TestUtil.CreateUser2RecurringObligation();
        _db.RecurringObligations.Add(user1Obligation);
        await _db.SaveChangesAsync();


        var controller = TestUtil.createAuthenticatedUserForController(_recurringController, TestUtil.user1ID);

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
            TestUtil.MakeFile("a.pdf"),
            TestUtil.MakeFile("b.pdf", "other content"),
        };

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

        Assert.Equal(3, attachments.Count);
        Assert.Contains(attachments, a => a.OriginalFileName == "a.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "b.pdf");
        Assert.Contains(attachments, a => a.OriginalFileName == "originalName");
        Assert.Equal(updateDto.Title, updated.Title);
        Assert.Equal(updateDto.DueOn, updated.DueOn);
        Assert.Equal(TestUtil.user1ID, updated.OwnerId);
        var createdResult = Assert.IsType<NoContentResult>(updateObligation);
    }
}


