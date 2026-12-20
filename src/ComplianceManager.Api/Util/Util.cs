namespace ComplianceManager.Api.Util;

using ComplianceManager.Api.Enums;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Components;

public class Util
{

    public static void AddChange<T>(
    List<ActivityChange> changes,
    string propertyName,
    T? oldValue,
    T? newValue)
    {
        if (EqualityComparer<T>.Default.Equals(oldValue, newValue))
            return;

        changes.Add(new ActivityChange
        {
            PropertyName = propertyName,
            OldValue = oldValue?.ToString(),
            NewValue = newValue?.ToString()
        });
    }

    public static ActivityHistory createHistoryFromCreated<T>(T obligation)
    where T : ITrackableEntity
    {
        var activityHistory = new ActivityHistory()
        {
            OwnerId = obligation.OwnerId,
            Timestamp = DateTime.UtcNow,
            EntityId = obligation.Id,
            EntityType = typeof(T).Name,
            Action = ActionType.Create,
            Description = $"Created {typeof(T).Name}"
        };

        return activityHistory;
    }

    public static ActivityHistory createHistoryFromUpdated<T>(T obligation, List<ActivityChange>? changes)
    where T : ITrackableEntity
    {
        var activityHistory = new ActivityHistory
        {
            OwnerId = obligation.OwnerId,
            Timestamp = DateTime.UtcNow,
            EntityId = obligation.Id,
            EntityType = typeof(T).Name,
            Action = ActionType.Update,
            Description = $"Updated {typeof(T).Name}",
            Changes = changes ?? []
        };
        return activityHistory;
    }


    public static List<ActivityChange>? getChangesFromUpdate(UpdateObligationDto updateDto, Obligation obligation, List<IFormFile> attachments)
    {
        var changes = new List<ActivityChange>();

        //Check if values were set - If yes, add changes. If not, use existing value since AddChange will values are unchanged
        AddChange<string>(changes, "Title", obligation.Title, string.IsNullOrEmpty(updateDto.Title) ? obligation.Title : updateDto.Title);
        AddChange<DateOnly>(changes, "Due Date", obligation.DueOn, updateDto.DueOn.HasValue ? updateDto.DueOn.Value : obligation.DueOn);
        AddChange<bool>(changes, "Is Complete", obligation.IsComplete, updateDto.IsComplete.HasValue ? updateDto.IsComplete.Value : obligation.IsComplete);


        attachments.ForEach((attachment) =>
        {
            ActivityChange attachmentsChange = new()
            {
                PropertyName = "Attachment",
                OldValue = "",
                NewValue = attachment.FileName
            };
            changes.Add(attachmentsChange);
        });

        return changes.Any() ? changes : null;
    }

    public static List<ActivityChange>? getChangesFromUpdate(UpdateRecurringObligationDTO updateDto, RecurringObligation obligation, List<IFormFile> attachments)
    {
        var changes = new List<ActivityChange>();

        //Check if values were set - If yes, add changes. If not, use existing value since AddChange will values are unchanged
        AddChange<string>(changes, "Title", obligation.Title, string.IsNullOrEmpty(updateDto.Title) ? obligation.Title : updateDto.Title);
        AddChange<DateOnly>(changes, "Due Date", obligation.DueOn, updateDto.DueOn.HasValue ? updateDto.DueOn.Value : obligation.DueOn);
        AddChange<RecurrenceFrequency>(changes, "Recurrence Frequencgy", obligation.RecurrenceFrequency, updateDto.RecurrenceFrequency.HasValue ? updateDto.RecurrenceFrequency.Value : obligation.RecurrenceFrequency);
        AddChange<bool>(changes, "Is Active", obligation.IsActive, updateDto.IsActive.HasValue ? updateDto.IsActive.Value : obligation.IsActive);

        attachments.ForEach((attachment) =>
        {
            ActivityChange attachmentsChange = new()
            {
                PropertyName = "Attachment",
                OldValue = "",
                NewValue = attachment.FileName
            };
            changes.Add(attachmentsChange);
        });

        return changes.Any() ? changes : null;
    }

}
