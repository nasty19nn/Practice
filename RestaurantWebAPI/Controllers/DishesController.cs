using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Models;
using RestaurantConsoleApp.Services;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DishesController : ControllerBase
    {
        private readonly DishService _dishService;

        public DishesController()
        {
            _dishService = new DishService();
        }

        /// <summary>
        /// Получить все блюда
        /// </summary>
        [HttpGet]
        public IActionResult GetDishes()
        {
            var dishes = _dishService.GetAllDishes();
            return Ok(dishes);
        }

        /// <summary>
        /// Получить доступные блюда
        /// </summary>
        [HttpGet("available")]
        public IActionResult GetAvailableDishes()
        {
            var dishes = _dishService.GetAvailableDishes();
            return Ok(dishes);
        }

        /// <summary>
        /// Получить блюдо по ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetDish(int id)
        {
            var dish = _dishService.GetDishById(id);
            if (dish == null)
                return NotFound(new { message = $"Блюдо с ID {id} не найдено" });

            return Ok(dish);
        }

        /// <summary>
        /// Обновить доступность блюда
        /// </summary>
        [HttpPatch("{id}/availability")]
        public IActionResult UpdateAvailability(int id, [FromBody] bool isAvailable)
        {
            var success = _dishService.UpdateDishAvailability(id, isAvailable);

            if (!success)
                return NotFound(new { message = $"Блюдо с ID {id} не найдено" });

            return Ok(new { message = $"Доступность блюда обновлена: {isAvailable}" });
        }
    }
}