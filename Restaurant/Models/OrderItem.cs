namespace RestaurantConsoleApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int DishId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtOrder { get; set; }

        public Dish Dish { get; set; }

        public decimal TotalPrice => Dish?.Price * Quantity ?? 0;
        public string TotalPriceFormatted => $"{TotalPrice:C}";
    }
}