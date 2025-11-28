using BeautyDB.Data.Interfaces;
using BeautyDB.Domain.Statistics;

namespace BeautyDB.Services;

/// <summary>
/// Сервис для расчёта статистики по бронированиям
/// </summary>
public class StatisticsService
{
    private readonly IReservationRepository _reservationRepository;

    public StatisticsService(IReservationRepository reservationRepository)
    {
        _reservationRepository = reservationRepository;
    }

    /// <summary>
    /// Получить распределение бронирований по статусам
    /// </summary>
    public List<StatusStatisticItem> GetReservationsByStatus(ReservationsFilter filter)
    {
        var reservations = _reservationRepository.GetAll(filter);
        return reservations
            .GroupBy(r => r.Status)
            .Select(g => new StatusStatisticItem
            {
                Status = g.Key,
                Count = g.Count()
            })
            .OrderBy(s => s.Status)
            .ToList();
    }

    /// <summary>
    /// Получить динамику бронирований по месяцам
    /// </summary>
    public List<MonthStatisticItem> GetReservationsByMonth(ReservationsFilter filter)
    {
        var reservations = _reservationRepository.GetAll(filter);
        return reservations
            .GroupBy(r => new { r.Date.Year, r.Date.Month })
            .Select(g => new MonthStatisticItem
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Count = g.Count()
            })
            .OrderBy(m => m.Year)
            .ThenBy(m => m.Month)
            .ToList();
    }

    /// <summary>
    /// Получить статистику по популярности мастеров
    /// </summary>
    public List<MasterStatisticItem> GetReservationsByMaster(ReservationsFilter filter)
    {
        var reservations = _reservationRepository.GetAll(filter);
        return reservations
            .Where(r => r.Master != null)
            .GroupBy(r => r.Master!.Name)
            .Select(g => new MasterStatisticItem
            {
                MasterName = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(m => m.Count)
            .ToList();
    }
}