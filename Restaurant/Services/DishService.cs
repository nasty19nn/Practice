using Npgsql;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services
{
    public class DishService
    {
        public List<Dish> GetAvailableDishes()
        {
            var dishes = new List<Dish>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT id, название, цена, количество_продаж 
                    FROM блюда 
                    WHERE ""в наличии"" = true 
                    ORDER BY название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dishes.Add(new Dish
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            SalesCount = reader.GetInt32(3),
                            IsAvailable = true
                        });
                    }
                }
            }
            return dishes;
        }

        public List<Dish> GetAllDishes()
        {
            var dishes = new List<Dish>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT id, название, цена, ""в наличии"", количество_продаж 
                    FROM блюда 
                    ORDER BY название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dishes.Add(new Dish
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            IsAvailable = reader.GetBoolean(3),
                            SalesCount = reader.GetInt32(4)
                        });
                    }
                }
            }
            return dishes;
        }

        public bool UpdateDishAvailability(int dishId, bool isAvailable)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    UPDATE блюда 
                    SET ""в наличии"" = @available 
                    WHERE id = @id
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", dishId);
                    cmd.Parameters.AddWithValue("@available", isAvailable);

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        public Dish? GetDishById(int dishId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT id, название, цена, ""в наличии"", количество_продаж 
                    FROM блюда 
                    WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", dishId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Dish
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                IsAvailable = reader.GetBoolean(3),
                                SalesCount = reader.GetInt32(4)
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}