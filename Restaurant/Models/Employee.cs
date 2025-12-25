namespace RestaurantConsoleApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public int PositionId { get; set; }
        public bool IsActive { get; set; }
        public DateTime HireDate { get; set; }

        public Position Position { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}