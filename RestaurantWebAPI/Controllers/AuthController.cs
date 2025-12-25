using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Models;
using RestaurantConsoleApp.Services;
using RestaurantWebAPI.DTOs;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController()
        {
            _authService = new AuthService();
        }

        /// <summary>
        /// Аутентификация сотрудника
        /// </summary>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var employee = _authService.Login(loginDto.Login, loginDto.Password);

            if (employee == null)
            {
                return Unauthorized(new { message = "Неверные учетные данные" });
            }

            return Ok(new
            {
                employee.Id,
                employee.FirstName,
                employee.LastName,
                employee.FullName,
                Position = employee.Position?.Title,
                Permissions = new
                {
                    CanCreateOrders = _authService.CanCreateOrders(employee.Id),
                    CanCreatePurchases = _authService.CanCreatePurchases(employee.Id),
                    CanViewAnalytics = _authService.CanViewAnalytics(employee.Id)
                }
            });
        }
    }
}