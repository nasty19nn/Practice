using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using Restaurant.Models;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace Restaurant.Services
{
    public class RecipesService
    {
        public List<Recipes> GetAllRecipes()
        {
            var recipes = new List<Recipes>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        r.id, r.id_блюда, r.id_ингредиента, r.расход_на_порцию,
                        б.id as блюдо_id, б.название as блюдо_название,
                        и.id as ингредиент_id, и.название as ингредиент_название,
                        и.единица_измерения
                    FROM рецепты r
                    JOIN блюда б ON r.id_блюда = б.id
                    JOIN ингредиенты и ON r.id_ингредиента = и.id
                    ORDER BY б.название, и.название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        recipes.Add(new Recipes
                        {
                            Id = reader.GetInt32(0),
                            DishId = reader.GetInt32(1),
                            IngredientId = reader.GetInt32(2),
                            ConsumptionPerPortion = reader.GetDecimal(3),
                            Dish = new Dish
                            {
                                Id = reader.GetInt32(4),
                                Name = reader.GetString(5)
                            },
                            Ingredient = new Ingredient
                            {
                                Id = reader.GetInt32(6),
                                Name = reader.GetString(7),
                                Unit = reader.GetString(8)
                            }
                        });
                    }
                }
            }

            return recipes;
        }

        public List<Recipes> GetRecipesByDishId(int dishId)
        {
            var recipes = new List<Recipes>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        r.id, r.id_блюда, r.id_ингредиента, r.расход_на_порцию,
                        и.id as ингредиент_id, и.название as ингредиент_название,
                        и.единица_измерения, и.текущий_остаток
                    FROM рецепты r
                    JOIN ингредиенты и ON r.id_ингредиента = и.id
                    WHERE r.id_блюда = @dishId
                    ORDER BY и.название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@dishId", dishId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            recipes.Add(new Recipes
                            {
                                Id = reader.GetInt32(0),
                                DishId = reader.GetInt32(1),
                                IngredientId = reader.GetInt32(2),
                                ConsumptionPerPortion = reader.GetDecimal(3),
                                Ingredient = new Ingredient
                                {
                                    Id = reader.GetInt32(4),
                                    Name = reader.GetString(5),
                                    Unit = reader.GetString(6),
                                    CurrentStock = reader.GetDecimal(7)
                                }
                            });
                        }
                    }
                }
            }

            return recipes;
        }

        public List<Recipes> GetRecipesByIngredientId(int ingredientId)
        {
            var recipes = new List<Recipes>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        r.id, r.id_блюда, r.id_ингредиента, r.расход_на_порцию,
                        б.id as блюдо_id, б.название as блюдо_название,
                        б.цена, б.""в наличии""
                    FROM рецепты r
                    JOIN блюда б ON r.id_блюда = б.id
                    WHERE r.id_ингредиента = @ingredientId
                    ORDER BY б.название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@ingredientId", ingredientId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            recipes.Add(new Recipes
                            {
                                Id = reader.GetInt32(0),
                                DishId = reader.GetInt32(1),
                                IngredientId = reader.GetInt32(2),
                                ConsumptionPerPortion = reader.GetDecimal(3),
                                Dish = new Dish
                                {
                                    Id = reader.GetInt32(4),
                                    Name = reader.GetString(5),
                                    Price = reader.GetDecimal(6),
                                    IsAvailable = reader.GetBoolean(7)
                                }
                            });
                        }
                    }
                }
            }

            return recipes;
        }

        public Recipes? GetRecipeById(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        r.id, r.id_блюда, r.id_ингредиента, r.расход_на_порцию,
                        б.id as блюдо_id, б.название as блюдо_название,
                        и.id as ингредиент_id, и.название as ингредиент_название,
                        и.единица_измерения
                    FROM рецепты r
                    JOIN блюда б ON r.id_блюда = б.id
                    JOIN ингредиенты и ON r.id_ингредиента = и.id
                    WHERE r.id = @id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Recipes
                            {
                                Id = reader.GetInt32(0),
                                DishId = reader.GetInt32(1),
                                IngredientId = reader.GetInt32(2),
                                ConsumptionPerPortion = reader.GetDecimal(3),
                                Dish = new Dish
                                {
                                    Id = reader.GetInt32(4),
                                    Name = reader.GetString(5)
                                },
                                Ingredient = new Ingredient
                                {
                                    Id = reader.GetInt32(6),
                                    Name = reader.GetString(7),
                                    Unit = reader.GetString(8)
                                }
                            };
                        }
                    }
                }
            }

            return null;
        }

        public int AddIngredientToRecipe(int dishId, int ingredientId, decimal consumption)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    INSERT INTO рецепты (id_блюда, id_ингредиента, расход_на_порцию)
                    VALUES (@dishId, @ingredientId, @consumption)
                    ON CONFLICT (id_блюда, id_ингредиента) 
                    DO UPDATE SET расход_на_порцию = @consumption
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@dishId", dishId);
                    cmd.Parameters.AddWithValue("@ingredientId", ingredientId);
                    cmd.Parameters.AddWithValue("@consumption", consumption);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public bool UpdateRecipeConsumption(int recipeId, decimal newConsumption)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    UPDATE рецепты 
                    SET расход_на_порцию = @consumption
                    WHERE id = @id
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", recipeId);
                    cmd.Parameters.AddWithValue("@consumption", newConsumption);

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        public bool RemoveIngredientFromRecipe(int recipeId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    DELETE FROM рецепты 
                    WHERE id = @id
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", recipeId);

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        public bool RemoveIngredientFromDish(int dishId, int ingredientId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    DELETE FROM рецепты 
                    WHERE id_блюда = @dishId AND id_ингредиента = @ingredientId
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@dishId", dishId);
                    cmd.Parameters.AddWithValue("@ingredientId", ingredientId);

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        // Проверка, достаточно ли ингредиентов для приготовления блюда
        public bool CanPrepareDish(int dishId, int portions)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        и.название,
                        и.текущий_остаток,
                        r.расход_на_порцию,
                        (и.текущий_остаток >= (r.расход_на_порцию * @portions)) as достаточно
                    FROM рецепты r
                    JOIN ингредиенты и ON r.id_ингредиента = и.id
                    WHERE r.id_блюда = @dishId";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@dishId", dishId);
                    cmd.Parameters.AddWithValue("@portions", portions);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bool isEnough = reader.GetBoolean(3);
                            if (!isEnough)
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }
    }
}
 
