using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantConsoleApp.Models;

namespace Restaurant.Models
{
    public class Recipes  // Измените internal на public
    {
        public int Id { get; set; }
        public int DishId { get; set; }
        public int IngredientId { get; set; }
        public decimal ConsumptionPerPortion { get; set; }

        public Dish Dish { get; set; }
        public Ingredient Ingredient { get; set; }

        // Для удобства отображения
        public string DishName => Dish?.Name;
        public string IngredientName => Ingredient?.Name;
        public string Unit => Ingredient?.Unit;
    }
}