namespace RestaurantConsoleApp.Models
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public int SalesCount { get; set; }

        public bool InStock { get; set; } = true; // Добавляем это свойство со значением по умолчани

        public string PriceFormatted => $"{Price:C}";
    }
}