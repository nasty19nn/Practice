using System.ComponentModel.DataAnnotations;

namespace RestaurantWebAPI.DTOs
{
    // DTO для добавления ингредиента в рецепты
    public class AddIngredientToRecipesDto
    {
        [Required(ErrorMessage = "ID блюда обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "ID блюда должен быть положительным числом")]
        public int DishId { get; set; }

        [Required(ErrorMessage = "ID ингредиента обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "ID ингредиента должен быть положительным числом")]
        public int IngredientId { get; set; }

        [Required(ErrorMessage = "Расход на порцию обязателен")]
        [Range(0.001, 1000, ErrorMessage = "Расход должен быть от 0.001 до 1000")]
        public decimal ConsumptionPerPortion { get; set; }
    }

    // DTO для обновления расхода ингредиента
    public class UpdateConsumptionDto
    {
        [Required(ErrorMessage = "Новый расход обязателен")]
        [Range(0.001, 1000, ErrorMessage = "Расход должен быть от 0.001 до 1000")]
        public decimal NewConsumption { get; set; }
    }

    // DTO для проверки возможности приготовления
    public class CheckPreparationDto
    {
        [Required(ErrorMessage = "Количество порций обязательно")]
        [Range(1, 100, ErrorMessage = "Количество порций должно быть от 1 до 100")]
        public int Portions { get; set; }
    }

    // DTO для создания новых рецептов с несколькими ингредиентами
    public class CreateRecipesDto
    {
        [Required(ErrorMessage = "ID блюда обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "ID блюда должен быть положительным числом")]
        public int DishId { get; set; }

        public List<RecipesIngredientDto> Ingredients { get; set; } = new List<RecipesIngredientDto>();
    }

    // DTO для ингредиента в рецептах
    public class RecipesIngredientDto
    {
        [Required(ErrorMessage = "ID ингредиента обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "ID ингредиента должен быть положительным числом")]
        public int IngredientId { get; set; }

        [Required(ErrorMessage = "Расход на порцию обязателен")]
        [Range(0.001, 1000, ErrorMessage = "Расход должен быть от 0.001 до 1000")]
        public decimal ConsumptionPerPortion { get; set; }
    }

    // DTO для ответа при получении рецептов
    public class RecipesResponseDto
    {
        public int Id { get; set; }
        public int DishId { get; set; }
        public string DishName { get; set; }
        public int IngredientId { get; set; }
        public string IngredientName { get; set; }
        public decimal ConsumptionPerPortion { get; set; }
        public string Unit { get; set; }
        public decimal? CurrentStock { get; set; }
        public decimal? NeededForPortions { get; set; }
    }

    // DTO для ответа при проверке возможности приготовления
    public class CanPrepareResponseDto
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public int Portions { get; set; }
        public bool CanPrepare { get; set; }
        public string Message { get; set; }
        public List<IngredientStatusDto> IngredientsStatus { get; set; } = new List<IngredientStatusDto>();
    }

    // DTO для статуса ингредиента
    public class IngredientStatusDto
    {
        public int IngredientId { get; set; }
        public string IngredientName { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal Needed { get; set; }
        public bool IsEnough { get; set; }
        public string Unit { get; set; }
    }
}