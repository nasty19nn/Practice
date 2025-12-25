using System.ComponentModel.DataAnnotations;

namespace RestaurantWebAPI.DTOs
{
    // DTO для создания заказа с несколькими блюдами
    public class OrderDto
    {
        [Required]
        [Range(1, 50)]
        public int TableNumber { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Должен быть хотя бы один элемент заказа")]
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        [Required]
        public int DishId { get; set; }

        [Required]
        [Range(1, 10)]
        public int Quantity { get; set; }
    }

    public class OrderResponseDto
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
        public string EmployeeName { get; set; }
        public List<OrderItemResponseDto> Items { get; set; } = new List<OrderItemResponseDto>();
        public decimal TotalPrice => Items.Sum(i => i.TotalPrice);
        public int TotalQuantity => Items.Sum(i => i.Quantity);
    }

    public class OrderItemResponseDto
    {
        public int DishId { get; set; }
        public string DishName { get; set; }
        public decimal DishPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => DishPrice * Quantity;
    }
}