using Microsoft.AspNetCore.Mvc;
using TrainingCenterWebApp.Models;

namespace TrainingCenterWebApp.Controllers;


[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Room>> GetAll()
    {
        var rooms = Database.DataStore.Rooms.AsEnumerable();
        return Ok(rooms.ToList());
    }
}