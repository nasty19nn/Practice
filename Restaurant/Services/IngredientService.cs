using Npgsql;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services
{
    public class IngredientService
    {
        public List<Ingredient> GetAllIngredients()
        {
            var ingredients = new List<Ingredient>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        id, название, единица_измерения, 
                        текущий_остаток, минимальный_запас
                    FROM ингредиенты 
                    ORDER BY название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ingredients.Add(new Ingredient
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Unit = reader.GetString(2),
                            CurrentStock = reader.GetDecimal(3),
                            MinStock = reader.GetDecimal(4)
                        });
                    }
                }
            }
            return ingredients;
        }

        // Добавляем новый метод для получения ингредиента по ID
        public Ingredient? GetIngredientById(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        id, название, единица_измерения, 
                        текущий_остаток, минимальный_запас
                    FROM ингредиенты 
                    WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Ingredient
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Unit = reader.GetString(2),
                                CurrentStock = reader.GetDecimal(3),
                                MinStock = reader.GetDecimal(4)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}