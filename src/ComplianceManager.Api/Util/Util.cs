namespace ComplianceManager.Api.Util;

using ComplianceManager.Api.Enums;
using ComplianceManager.Api.Models;
using Microsoft.AspNetCore.Components;

public class Util
{

    private static void AddChange<T>(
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

    private static string getDescriptionVerb(ActionType actionType)
    {
        switch (actionType)
        {
            case ActionType.Create:
                return "Created";
            case ActionType.Delete:
                return "Deleted";
            case ActionType.Update:
                return "Updated";
            default:
                return "Error";
        }
    }

    public static ActivityHistory CreateHistoryFromAction<T>(T obligation, ActionType action)
    where T : ITrackableEntity
    {
        var activityHistory = new ActivityHistory()
        {
            OwnerId = obligation.OwnerId,
            Timestamp = DateTime.UtcNow,
            EntityId = obligation.Id,
            EntityType = typeof(T).Name,
            Action = action,
            Description = $"${getDescriptionVerb(action)} {typeof(T).Name}"
        };

        return activityHistory;
    }

    public static ActivityHistory CreateHistoryFromUpdated<T>(T obligation, List<ActivityChange>? changes)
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

    // public static ActivityHistory CreateHistoryFromDeleted<T>(T obligation)
    //     where T : ITrackableEntity
    // {
    //     var activityHistory = new ActivityHistory()
    //     {
    //         OwnerId = obligation.OwnerId,
    //         Timestamp = DateTime.UtcNow,
    //         EntityId = obligation.Id,
    //         EntityType = typeof(T).Name,
    //         Action = ActionType.Update,
    //         Description = $"Updated {typeof(T).Name}"
    //     };

    //     return activityHistory;
    // }


    public static List<ActivityChange>? GetChangesFromUpdate(UpdateObligationDto updateDto, Obligation obligation, List<IFormFile> attachments)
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

    public static List<ActivityChange>? GetChangesFromUpdate(UpdateRecurringObligationDTO updateDto, RecurringObligation obligation, List<IFormFile> attachments)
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
