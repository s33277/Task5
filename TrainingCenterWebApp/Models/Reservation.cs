using System.ComponentModel.DataAnnotations;

namespace TrainingCenterWebApp.Models;

public class Reservation
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    
    [Required]
    public string OrganizerName { get; set; }
    
    [Required]
    public string Topic { get; set; }
    
    public DateOnly Date { get; set; }
    
    public DateTime StartTime { get; set; }
    
    public DateTime EndTime { get; set; }
    
    public string Status { get; set; }
}