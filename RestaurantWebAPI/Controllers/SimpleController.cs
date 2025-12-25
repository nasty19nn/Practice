using Microsoft.AspNetCore.Mvc;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/simple")]
    public class SimpleController : ControllerBase
    {
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { Message = "API работает!", Time = DateTime.Now });
        }
    }
}