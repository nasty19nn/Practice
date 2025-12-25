namespace RestaurantConsoleApp.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int TableNumber { get; set; }
        public int EmployeeId { get; set; }
        public string Status { get; set; }

        public Employee Employee { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Свойства для вычисления
        public decimal TotalPrice => OrderItems.Sum(item => item.TotalPrice);
        public string TotalPriceFormatted => $"{TotalPrice:C}";
        public int TotalQuantity => OrderItems.Sum(item => item.Quantity);
    }
}