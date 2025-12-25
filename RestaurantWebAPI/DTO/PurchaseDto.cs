using System.ComponentModel.DataAnnotations;

namespace RestaurantWebAPI.DTOs
{
    public class PurchaseDto
    {
        [Required(ErrorMessage = "ID поставщика обязателен")]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "ID ингредиента обязателен")]
        public int IngredientId { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(0.1, 1000, ErrorMessage = "Количество должно быть от 0.1 до 1000")]
        public decimal Quantity { get; set; }
    }

    public class UpdatePurchaseStatusDto  // ← РАЗНЫЙ КЛАСС для закупок!
    {
        [Required(ErrorMessage = "Статус обязателен")]
        public string Status { get; set; }
    }
}