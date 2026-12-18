using ComplianceManager.Api.Models;

public interface IAttachmentService
{


    Task<DBResult> UploadAttachmentsToS3AndDB(
        bool isRecurring,
        int obligationId,
        List<IFormFile> attachments);

    Task<DBResult> DeleteAttachmentsFromS3AndDB(ICollection<ObligationAttachment> obligationAttachments0);

}
