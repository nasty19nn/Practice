// RestaurantWebAPI/Controllers/RecipesController.cs
using Microsoft.AspNetCore.Mvc;
using Restaurant.Services;
using RestaurantConsoleApp.Services;
using RestaurantConsoleApp.Services;
using System.Linq;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly RecipesService _recipesService;
        private readonly DishService _dishService;
        private readonly IngredientService _ingredientService;

        public RecipesController()
        {
            _recipesService = new RecipesService();
            _dishService = new DishService();
            _ingredientService = new IngredientService();
        }

        /// <summary>
        /// Получить рецепты блюда (ингредиенты)
        /// </summary>
        [HttpGet("dish/{dishId}")]
        public IActionResult GetDishRecipes(int dishId)
        {
            try
            {
                var recipes = _recipesService.GetRecipesByDishId(dishId);

                var result = recipes.Select(recipe =>
                {
                    return new
                    {
                        id = recipe.Id,
                        dishId = recipe.DishId,
                        ingredientId = recipe.IngredientId,
                        amountPerServing = recipe.ConsumptionPerPortion,
                        consumptionPerPortion = recipe.ConsumptionPerPortion,
                        ingredientName = recipe.Ingredient?.Name ?? "Неизвестный ингредиент",
                        unit = recipe.Ingredient?.Unit ?? "",
                        currentStock = recipe.Ingredient?.CurrentStock ?? 0,
                        currentRemainder = recipe.Ingredient?.CurrentStock ?? 0,
                        minimumStock = recipe.Ingredient?.MinStock ?? 0,
                        isSufficient = (recipe.Ingredient?.CurrentStock ?? 0) >= recipe.ConsumptionPerPortion
                    };
                }).OrderBy(r => r.ingredientName).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении рецептов: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить все рецепты
        /// </summary>
        [HttpGet]
        public IActionResult GetAllRecipes()
        {
            try
            {
                var recipes = _recipesService.GetAllRecipes();

                var result = recipes.Select(recipe =>
                {
                    return new
                    {
                        id = recipe.Id,
                        dishId = recipe.DishId,
                        dishName = recipe.Dish?.Name ?? "Неизвестное блюдо",
                        ingredientId = recipe.IngredientId,
                        ingredientName = recipe.Ingredient?.Name ?? "Неизвестный ингредиент",
                        amountPerServing = recipe.ConsumptionPerPortion,
                        consumptionPerPortion = recipe.ConsumptionPerPortion,
                        unit = recipe.Ingredient?.Unit ?? "",
                        dishPrice = recipe.Dish?.Price ?? 0,
                        dishIsAvailable = recipe.Dish?.IsAvailable ?? false
                    };
                })
                .OrderBy(r => r.dishName)
                .ThenBy(r => r.ingredientName)
                .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении рецептов: {ex.Message}" });
            }
        }

        /// <summary>
        /// Проверить, можно ли приготовить блюдо (хватает ли ингредиентов)
        /// </summary>
        [HttpGet("dish/{dishId}/can-prepare")]
        public IActionResult CanPrepareDish(int dishId, [FromQuery] int portions = 1)
        {
            try
            {
                // Используем метод из сервиса RecipesService, если он есть
                // В противном случае реализуем логику здесь

                var recipes = _recipesService.GetRecipesByDishId(dishId);

                var missingIngredients = new List<object>();
                var canPrepare = true;

                foreach (var recipe in recipes)
                {
                    var requiredAmount = recipe.ConsumptionPerPortion * portions;
                    var availableAmount = recipe.Ingredient?.CurrentStock ?? 0;
                    var isSufficient = availableAmount >= requiredAmount;

                    if (!isSufficient)
                    {
                        missingIngredients.Add(new
                        {
                            ingredientId = recipe.IngredientId,
                            ingredientName = recipe.Ingredient?.Name ?? "Неизвестный ингредиент",
                            required = requiredAmount,
                            available = availableAmount,
                            isSufficient = false
                        });
                        canPrepare = false;
                    }
                }

                return Ok(new
                {
                    dishId = dishId,
                    portions = portions,
                    canPrepare = canPrepare,
                    missingIngredients = missingIngredients,
                    message = canPrepare
                        ? $"Достаточно ингредиентов для приготовления {portions} порций"
                        : $"Недостаточно ингредиентов для приготовления {portions} порций"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при проверке возможности приготовления: {ex.Message}" });
            }
        }

        /// <summary>
        /// Найти рецепты по ID ингредиента
        /// </summary>
        [HttpGet("ingredient/{ingredientId}")]
        public IActionResult GetRecipesByIngredientId(int ingredientId)
        {
            try
            {
                // Проверяем существование ингредиента
                var allIngredients = _ingredientService.GetAllIngredients();
                var ingredient = allIngredients.FirstOrDefault(i => i.Id == ingredientId);

                if (ingredient == null)
                {
                    return NotFound(new { message = $"Ингредиент с ID {ingredientId} не найден" });
                }

                var recipes = _recipesService.GetRecipesByIngredientId(ingredientId);
                var allDishes = _dishService.GetAllDishes();

                var result = recipes.Select(recipe =>
                {
                    var dish = allDishes.FirstOrDefault(d => d.Id == recipe.DishId);

                    return new
                    {
                        id = recipe.Id,
                        dishId = recipe.DishId,
                        dishName = dish?.Name ?? "Неизвестное блюдо",
                        dishPrice = dish?.Price ?? 0,
                        dishIsAvailable = dish?.IsAvailable ?? false,
                        ingredientId = recipe.IngredientId,
                        ingredientName = ingredient.Name,
                        amountPerServing = recipe.ConsumptionPerPortion,
                        consumptionPerPortion = recipe.ConsumptionPerPortion,
                        unit = ingredient.Unit,
                        requiredAmount = recipe.ConsumptionPerPortion,
                        currentStock = ingredient.CurrentStock,
                        isSufficient = ingredient.CurrentStock >= recipe.ConsumptionPerPortion
                    };
                })
                .OrderBy(r => r.dishName)
                .ToList();

                if (!result.Any())
                {
                    return NotFound(new { message = $"Рецепты с ингредиентом ID {ingredientId} не найдены" });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при поиске рецептов по ингредиенту: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить все ингредиенты с их остатками
        /// </summary>
        [HttpGet("ingredients/with-stocks")]
        public IActionResult GetIngredientsWithStocks()
        {
            try
            {
                var allIngredients = _ingredientService.GetAllIngredients();

                var result = allIngredients
                    .OrderBy(i => i.Name)
                    .Select(ingredient =>
                    {
                        // Получаем рецепты для этого ингредиента
                        var recipes = _recipesService.GetRecipesByIngredientId(ingredient.Id);

                        return new
                        {
                            id = ingredient.Id,
                            name = ingredient.Name,
                            unit = ingredient.Unit,
                            currentStock = ingredient.CurrentStock,
                            current_remainder = ingredient.CurrentStock,
                            minimumStock = ingredient.MinStock,
                            usedInDishesCount = recipes.Count,
                            // Информация о первых 3 блюдах (для примера)
                            usedInDishes = recipes.Take(3).Select(r =>
                                new { dishId = r.DishId, dishName = r.Dish?.Name ?? "Неизвестно" }).ToList()
                        };
                    })
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении ингредиентов: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить детальную информацию о рецепте
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetRecipeById(int id)
        {
            try
            {
                var recipe = _recipesService.GetRecipeById(id);
                if (recipe == null)
                {
                    return NotFound(new { message = $"Рецепт с ID {id} не найден" });
                }

                var result = new
                {
                    id = recipe.Id,
                    dish = new
                    {
                        id = recipe.Dish?.Id ?? 0,
                        name = recipe.Dish?.Name ?? "Неизвестное блюдо",
                        price = recipe.Dish?.Price ?? 0,
                        isAvailable = recipe.Dish?.IsAvailable ?? false
                    },
                    ingredient = new
                    {
                        id = recipe.Ingredient?.Id ?? 0,
                        name = recipe.Ingredient?.Name ?? "Неизвестный ингредиент",
                        unit = recipe.Ingredient?.Unit ?? "",
                        currentStock = recipe.Ingredient?.CurrentStock ?? 0,
                        minimumStock = recipe.Ingredient?.MinStock ?? 0
                    },
                    amountPerServing = recipe.ConsumptionPerPortion,
                    consumptionPerPortion = recipe.ConsumptionPerPortion
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении рецепта: {ex.Message}" });
            }
        }

        /// <summary>
        /// Простой поиск рецептов по названию ингредиента
        /// </summary>
        [HttpGet("search")]
        public IActionResult SearchRecipes([FromQuery] string ingredientName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ingredientName))
                {
                    return BadRequest(new { message = "Необходимо указать название ингредиента для поиска" });
                }

                var allIngredients = _ingredientService.GetAllIngredients()
                    .Where(i => i.Name.ToLower().Contains(ingredientName.ToLower()))
                    .ToList();

                if (!allIngredients.Any())
                {
                    return NotFound(new { message = $"Ингредиенты с названием '{ingredientName}' не найдены" });
                }

                var result = new List<object>();

                foreach (var ingredient in allIngredients)
                {
                    var recipes = _recipesService.GetRecipesByIngredientId(ingredient.Id);

                    if (recipes.Any())
                    {
                        result.Add(new
                        {
                            ingredientId = ingredient.Id,
                            ingredientName = ingredient.Name,
                            unit = ingredient.Unit,
                            currentStock = ingredient.CurrentStock,
                            dishesCount = recipes.Count,
                            dishes = recipes.Select(r => new
                            {
                                dishId = r.DishId,
                                dishName = r.Dish?.Name ?? "Неизвестное блюдо",
                                amountPerServing = r.ConsumptionPerPortion
                            }).ToList()
                        });
                    }
                }

                if (!result.Any())
                {
                    return NotFound(new { message = $"Рецепты с ингредиентом '{ingredientName}' не найдены" });
                }

                return Ok(new
                {
                    searchTerm = ingredientName,
                    totalFound = result.Count,
                    ingredients = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при поиске рецептов: {ex.Message}" });
            }
        }
    }
}