using ComplianceManager.Api.Controllers;
using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace ComplianceManager.Api.Tests;

public class AttachmentsControllerTests : IAsyncLifetime
{
    private IFileStorageService _fileStorage = null!;
    private AppDbContext _db = null!;
    private AttachmentsController _attachmentController = null!;

    public async Task InitializeAsync()
    {
        _db = await TestUtil.CreateDatabase();
        _fileStorage = new FakeFileStorageService();
        _attachmentController = new AttachmentsController(_db, _fileStorage, NullLogger<AttachmentsController>.Instance);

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
