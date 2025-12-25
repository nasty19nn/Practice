// RestaurantWebAPI/Controllers/IngredientsController.cs
using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Models;
using RestaurantConsoleApp.Services;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngredientsController : ControllerBase
    {
        private readonly IngredientService _ingredientService;

        public IngredientsController()
        {
            _ingredientService = new IngredientService();
        }

        /// <summary>
        /// Получить все ингредиенты
        /// </summary>
        [HttpGet]
        public IActionResult GetIngredients()
        {
            var ingredients = _ingredientService.GetAllIngredients();
            return Ok(ingredients);
        }

        /// <summary>
        /// Получить ингредиенты для пополнения запасов
        /// </summary>
        [HttpGet("restock")]
        public IActionResult GetIngredientsToRestock()
        {
            var ingredients = _ingredientService.GetAllIngredients()
                .Where(i => i.CurrentStock < i.MinStock)
                .ToList();

            return Ok(ingredients);
        }

       
    }
}