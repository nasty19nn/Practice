namespace RestaurantConsoleApp.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int IngredientId { get; set; }
        public int EmployeeId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string Status { get; set; }

        public Employee Employee { get; set; }
        public Ingredient Ingredient { get; set; }
        public Supplier Supplier { get; set; }
    }
}