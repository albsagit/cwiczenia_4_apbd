using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data;

public static class InMemoryDataStore
{
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Aula 101", BuildingCode = "A", Floor = 1, Capacity = 60, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 202", BuildingCode = "A", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Seminar 12", BuildingCode = "B", Floor = 1, Capacity = 18, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Workshop 7", BuildingCode = "B", Floor = 0, Capacity = 30, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Consulting 3", BuildingCode = "C", Floor = 3, Capacity = 10, HasProjector = false, IsActive = true }
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak", Topic = "REST Basics", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska", Topic = "HTTP Workshop", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(14, 0), Status = "planned" },
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Marek Zielinski", Topic = "Consultation", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 30), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 5, OrganizerName = "Ewa Wisniewska", Topic = "API Design", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(15, 0), EndTime = new TimeOnly(17, 0), Status = "cancelled" },
        new Reservation { Id = 5, RoomId = 1, OrganizerName = "Piotr Krawczyk", Topic = "Architecture Review", Date = new DateOnly(2026, 5, 13), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(10, 0), Status = "planned" }
    ];
}
