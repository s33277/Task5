using Microsoft.AspNetCore.Mvc;
using TrainingCenterWebApp.Models;

namespace TrainingCenterWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId
        )
    {
        var reservations = Database.DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);
        
        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        
        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        
        return Ok(reservations.ToList());
    }
    
    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = Database.DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound($"Reservation with id {id} not found.");

        return Ok(reservation);
    }
    
    [HttpPost]
    public ActionResult<Reservation> Create(Reservation reservation)
    {
        var room = Database.DataStore.Rooms
            .FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return NotFound($"Room with id {reservation.RoomId} not found.");
        if (!room.IsActive)
            return NotFound($"Room with id {reservation.RoomId} is not active.");
        
        var conflict = Database.DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime
        );
        if (conflict)
            return Conflict("Reservation overlaps with an existing one.");
        
        reservation.Id = Database.DataStore.NextReservationId;
        Database.DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }
    
    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update(int id, Reservation reservation)
    {
        var oldReservation = Database.DataStore.Reservations
            .FirstOrDefault(r => r.Id == id);

        if (oldReservation == null)
            return NotFound($"Reservation with id {id} not found.");

        
        var room = Database.DataStore.Rooms
            .FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return NotFound($"Room with id {reservation.RoomId} not found.");
        if (!room.IsActive)
            return NotFound($"Room with id {reservation.RoomId} is not active.");
        
        var conflict = Database.DataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            reservation.StartTime < r.EndTime &&
            reservation.EndTime > r.StartTime
        );
        if (conflict)
            return Conflict("Reservation overlaps with an existing one.");
        
        
        oldReservation.RoomId = reservation.RoomId;
        oldReservation.OrganizerName = reservation.OrganizerName;
        oldReservation.Topic = reservation.Topic;
        oldReservation.Date = reservation.Date;
        oldReservation.StartTime = reservation.StartTime;
        oldReservation.EndTime = reservation.EndTime;
        oldReservation.Status = reservation.Status;

        return Ok(oldReservation);
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = Database.DataStore.Reservations
            .FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound($"Reservation with id {id} not found.");

        Database.DataStore.Reservations.Remove(reservation);

        return NoContent();
    }
}