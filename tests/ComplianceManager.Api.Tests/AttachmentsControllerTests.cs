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

public class AttachmentsControllerTests : IAsyncLifetime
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
        _attachmentController = new AttachmentsController(_db, _fileStorage);

    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
    }


    [Fact]
    public async Task Delete_DeletesAttachment()
    {

        var user1Obligation = TestUtil.CreateUser1Obligation();

        _db.Obligations.Add(user1Obligation);

        await _db.SaveChangesAsync();

        var attachment = new ObligationAttachment
        {
            ObligationId = user1Obligation.Id
        };

        _db.ObligationAttachments.AddRange(attachment);

        await _db.SaveChangesAsync();

        var controller = TestUtil.createAuthenticatedUserForController(_attachmentController, user1Obligation.OwnerId);

        var result = await controller.Delete(attachment.Id);

        Assert.IsType<NoContentResult>(result);

        Assert.Empty(_db.ObligationAttachments);

    }


}
