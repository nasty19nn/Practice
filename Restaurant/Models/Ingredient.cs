namespace RestaurantConsoleApp.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal MinStock { get; set; }

        public bool NeedsRestocking => CurrentStock < MinStock;
        public decimal NeededAmount => MinStock - CurrentStock;
    }
}