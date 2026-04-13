using Microsoft.AspNetCore.Mvc;
using System.Data;
using Event_Registration_System.BLL;

namespace Event_Registration_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        [HttpGet("all")]
        public IActionResult GetAllEvents()
        {
            DataTable dt = clsEvent.GetAllEvents();
            if (dt.Rows.Count == 0)
                return NotFound("No events found.");

            var eventsList = dt.AsEnumerable().Select(row => new {
                EventID = row["EventID"],
                Title = row["Title"],
                Date = row["EventDate"],
                Location = row["Location"],
                Capacity = row["MaxCapacity"],
                Available = (int)row["MaxCapacity"] - (int)row["CurrentOccupancy"]
            });

            return Ok(eventsList);
        }

        [HttpGet("{id}")]
        public IActionResult GetEventById(int id)
        {
            clsEvent ev = clsEvent.Find(id);
            if (ev == null)
                return NotFound($"Event with ID {id} not found.");

            return Ok(ev);
        }
    }
}