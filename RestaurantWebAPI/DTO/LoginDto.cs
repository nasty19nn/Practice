using System.ComponentModel.DataAnnotations;

namespace RestaurantWebAPI.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Логин обязателен")]
        public string Login { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        public string Password { get; set; }
    }
}