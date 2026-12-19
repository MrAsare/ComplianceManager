public class ActivityHistory
{
    public int Id { get; set; }
    public required string OwnerId { get; set; }
    public required ActionType Action { get; set; }
    public required DateTime Timestamp { get; set; }
    public required int EntityId { get; set; }
    public required string EntityType { get; set; }
    public required string Description { get; set; }

    public List<ActivityChange> Changes { get; set; } = [];
}
