namespace BeautyDB.Data.Interfaces;

public record ReservationsFilter
{
    public static ReservationsFilter Empty => new();
    
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
}