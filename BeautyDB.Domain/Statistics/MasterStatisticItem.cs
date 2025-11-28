namespace BeautyDB.Domain.Statistics;

public record MasterStatisticItem
{
    public required string MasterName { get; set; }
    public required int Count { get; set; }
}