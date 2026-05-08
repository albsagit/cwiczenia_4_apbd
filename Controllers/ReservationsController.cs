using Microsoft.AspNetCore.Mvc;
using TrainingCenterApi.Data;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = InMemoryDataStore.Reservations.AsEnumerable();

        if (date.HasValue)
        {
            query = query.Where(r => r.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(query);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById([FromRoute] int id)
    {
        var reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        return reservation is null ? NotFound() : Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        var room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
        {
            return NotFound(new { message = "Room does not exist." });
        }

        if (!room.IsActive)
        {
            return Conflict(new { message = "Cannot add reservation for inactive room." });
        }

        if (HasConflict(reservation))
        {
            return Conflict(new { message = "Reservation time conflicts with an existing reservation." });
        }

        reservation.Id = InMemoryDataStore.Reservations.Count == 0
            ? 1
            : InMemoryDataStore.Reservations.Max(r => r.Id) + 1;

        InMemoryDataStore.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] Reservation updated)
    {
        var existing = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null)
        {
            return NotFound();
        }

        var room = InMemoryDataStore.Rooms.FirstOrDefault(r => r.Id == updated.RoomId);
        if (room is null)
        {
            return NotFound(new { message = "Room does not exist." });
        }

        if (!room.IsActive)
        {
            return Conflict(new { message = "Cannot assign reservation to inactive room." });
        }

        updated.Id = id;
        if (HasConflict(updated, id))
        {
            return Conflict(new { message = "Reservation time conflicts with an existing reservation." });
        }

        existing.RoomId = updated.RoomId;
        existing.OrganizerName = updated.OrganizerName;
        existing.Topic = updated.Topic;
        existing.Date = updated.Date;
        existing.StartTime = updated.StartTime;
        existing.EndTime = updated.EndTime;
        existing.Status = updated.Status;

        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var reservation = InMemoryDataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound();
        }

        InMemoryDataStore.Reservations.Remove(reservation);
        return NoContent();
    }

    private static bool HasConflict(Reservation candidate, int? ignoredId = null)
    {
        return InMemoryDataStore.Reservations.Any(existing =>
            existing.RoomId == candidate.RoomId
            && existing.Date == candidate.Date
            && (!ignoredId.HasValue || existing.Id != ignoredId.Value)
            && candidate.StartTime < existing.EndTime
            && candidate.EndTime > existing.StartTime);
    }
}
