using System.ComponentModel.DataAnnotations;

namespace RestaurantWebAPI.DTOs
{
    public class UpdateStatusDto
    {
        [Required(ErrorMessage = "Статус обязателен")]
        public string Status { get; set; }
    }
}