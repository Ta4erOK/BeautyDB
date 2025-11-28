namespace BeautyDB.Data.InMemory;

using BeautyDB.Data.Interfaces;
using BeautyDB.Domain;

public class ReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _reservations = new();

    public ReservationRepository()
    {
        SeedData();
    }

    public List<Reservation> GetAll(ReservationsFilter filter)
    {
        var result = _reservations.AsEnumerable();

        if (filter.StartDate.HasValue)
            result = result.Where(x => x.Date >= filter.StartDate.Value);
        if (filter.EndDate.HasValue)
            result = result.Where(x => x.Date <= filter.EndDate.Value);

        return result.Select(r => r.Clone()).ToList();
    }

    public Guid Add(Reservation reservation)
    {
        var clone = reservation.Clone();
        clone.Id = Guid.NewGuid();
        _reservations.Add(clone);
        return clone.Id;
    }

    public void Update(Reservation reservation)
    {
        var index = _reservations.FindIndex(r => r.Id == reservation.Id);
        if (index >= 0)
        {
            _reservations[index] = reservation.Clone();
        }
    }

    public void Delete(Reservation reservation)
    {
        _reservations.RemoveAll(r => r.Id == reservation.Id);
    }

    private void SeedData()
    {
        var statuses = new[]
        {
            ReservationStatus.Created,
            ReservationStatus.Confirmed,
            ReservationStatus.InProgress,
            ReservationStatus.Cancelled,
            ReservationStatus.Done
        };

        var masters = new[]
        {
            new Master { Id = Guid.NewGuid(), Name = "Анна Петрова", },
            new Master { Id = Guid.NewGuid(), Name = "Мария Сидорова", },
            new Master { Id = Guid.NewGuid(), Name = "Елена Иванова", },
            new Master { Id = Guid.NewGuid(), Name = "Ольга Смирнова", },
            new Master { Id = Guid.NewGuid(), Name = "Татьяна Волкова", }
        };

        var services = new[]
        {
            "Маникюр",
            "Педикюр",
            "Окрашивание",
            "Стрижка женская",
            "Стрижка мужская",
            "Укладка",
            "Массаж",
            "Чистка лица",
            "Эпиляция",
            "Макияж"
        };

        var random = new Random();
        var today = DateTime.Today;

        for (int i = 0; i < 50; i++)
        {
            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                Client = new Client
                {
                    Name = $"Клиент {i + 1}",
                    Phone = $"+7900{random.Next(1000000, 9999999)}"
                },
                Master = masters[random.Next(masters.Length)],
                ServiceDescription = services[random.Next(services.Length)],
                Date = DateOnly.FromDateTime(today.AddDays(-random.Next(0, 180))), 
                StartTime = TimeOnly.FromTimeSpan(TimeSpan.FromHours(9).Add(TimeSpan.FromMinutes(random.Next(0, 12) * 30))), 
                Duration = TimeSpan.FromMinutes(30 * (random.Next(1, 5))), 
                Status = statuses[random.Next(statuses.Length)]
            };

            _reservations.Add(reservation);
        }
    }
}