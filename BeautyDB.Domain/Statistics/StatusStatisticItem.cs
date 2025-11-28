namespace BeautyDB.Domain.Statistics;

using BeautyDB.Domain;

public record StatusStatisticItem
{
    public required ReservationStatus Status { get; set; }
    public required int Count { get; set; }
}