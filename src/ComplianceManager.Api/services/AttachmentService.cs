using ComplianceManager.Api.Data;
using ComplianceManager.Api.Models;
using Microsoft.EntityFrameworkCore;

public class AttachmentService : IAttachmentService
{
    private readonly AppDbContext _db;
    private readonly IFileStorageService _fileStorage;


    public AttachmentService(
        AppDbContext db,
        IFileStorageService fileStorage)
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    public async Task<DBResult> UploadAttachmentsToS3AndDB(
        bool isRecurring,
        int obligationId,
        List<IFormFile> attachments)
    {
        var uploadedKeys = new List<string>();

        try
        {
            foreach (var file in attachments)
            {
                var S3ObjectKey = $"{(isRecurring ? "recurringobligations" : "obligations")}/{obligationId}/attachments/{Guid.NewGuid()}";

                if (file.Length == 0) continue;

                using var stream = file.OpenReadStream();

                uploadedKeys.Add(S3ObjectKey);

                await _fileStorage.UploadAsync(
                S3ObjectKey,
                stream,
                file.ContentType
                );


                var obligationAttachment = new ObligationAttachment
                {
                    OriginalFileName = Path.GetFileName(file.FileName),
                    S3ObjectKey = S3ObjectKey
                };

                if (isRecurring)
                {
                    obligationAttachment.RecurringObligationId = obligationId;
                }
                else
                {
                    obligationAttachment.ObligationId = obligationId;
                }

                _db.ObligationAttachments.Add(obligationAttachment);

            }
            return new DBResult
            {
                Success = true
            };
        }
        catch (Exception ex)
        {
            foreach (var key in uploadedKeys)
            {
                try
                {
                    await _fileStorage.DeleteAsync(key);
                }
                catch (Exception cleanupException)
                {
                    Console.WriteLine(ex);
                    Console.WriteLine(cleanupException);
                }
            }
            return new DBResult
            {
                Success = false,
                ErrorMessage = "Failed to upload files to S3 while creating obligation"
            };
        }
    }

    public async Task<DBResult> DeleteAttachmentsFromS3AndDB(
        ICollection<ObligationAttachment> obligationAttachments)
    {
        try
        {
            //Have some sort of retry logic for deletions later
            foreach (var attachment in obligationAttachments)
            {
                await _fileStorage.DeleteAsync(attachment.S3ObjectKey);
            }
        }
        catch (Exception e)
        {
            //Log for later
            Console.WriteLine(e);
            return new DBResult
            {
                Success = false,
                ErrorMessage = "Failed to delete files from S3"
            };
        }

        return new DBResult
        {
            Success = true
        };

    }

}
