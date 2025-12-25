// PurchaseService.cs
using Npgsql;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services
{
    public class PurchaseService
    {
        public List<Purchase> GetAllPurchases()
        {
            var purchases = new List<Purchase>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        з.id, 
                        з.количество, 
                        з.дата_заказа, 
                        з.дата_поставки, 
                        з.статус,
                        п.id as supplier_id, 
                        п.название as supplier_name,
                        и.id as ingredient_id, 
                        и.название as ingredient_name,
                        с.id as employee_id, 
                        с.имя, 
                        с.фамилия
                    FROM закупки з
                    JOIN поставщики п ON з.id_поставщика = п.id
                    JOIN ингредиенты и ON з.id_ингредиента = и.id
                    JOIN сотрудники с ON з.id_сотрудника = с.id
                    ORDER BY з.дата_заказа DESC";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        purchases.Add(new Purchase
                        {
                            Id = reader.GetInt32(0),
                            Quantity = reader.GetDecimal(1),
                            OrderDate = reader.GetDateTime(2),
                            DeliveryDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                            Status = reader.GetString(4),
                            SupplierId = reader.GetInt32(5),
                            Supplier = new Supplier
                            {
                                Id = reader.GetInt32(5),
                                Name = reader.GetString(6)
                            },
                            IngredientId = reader.GetInt32(7),
                            Ingredient = new Ingredient
                            {
                                Id = reader.GetInt32(7),
                                Name = reader.GetString(8)
                            },
                            EmployeeId = reader.GetInt32(9),
                            Employee = new Employee
                            {
                                Id = reader.GetInt32(9),
                                FirstName = reader.GetString(10),
                                LastName = reader.GetString(11)
                            }
                        });
                    }
                }
            }
            return purchases;
        }

        public int CreatePurchase(int supplierId, int ingredientId, int employeeId, decimal quantity)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    INSERT INTO закупки 
                    (id_поставщика, id_ингредиента, id_сотрудника, количество, статус, дата_заказа) 
                    VALUES (@supplier, @ingredient, @emp, @qty, 'заказано', CURRENT_DATE)
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@supplier", supplierId);
                    cmd.Parameters.AddWithValue("@ingredient", ingredientId);
                    cmd.Parameters.AddWithValue("@emp", employeeId);
                    cmd.Parameters.AddWithValue("@qty", quantity);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        // ДОБАВЬТЕ ЭТОТ МЕТОД
        public bool UpdatePurchaseStatus(int purchaseId, string newStatus)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    UPDATE закупки 
                    SET статус = @status,
                        дата_поставки = CASE 
                            WHEN @status = 'доставлено' THEN CURRENT_DATE 
                            ELSE дата_поставки 
                        END
                    WHERE id = @id
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", purchaseId);
                    cmd.Parameters.AddWithValue("@status", newStatus);

                    var result = cmd.ExecuteScalar();
                    return result != null;
                }
            }
        }

        // ДОПОЛНИТЕЛЬНО: Метод для получения закупки по ID (опционально)
        public Purchase GetPurchaseById(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        з.id, 
                        з.количество, 
                        з.дата_заказа, 
                        з.дата_поставки, 
                        з.статус,
                        п.id as supplier_id, 
                        п.название as supplier_name,
                        и.id as ingredient_id, 
                        и.название as ingredient_name,
                        с.id as employee_id, 
                        с.имя, 
                        с.фамилия
                    FROM закупки з
                    JOIN поставщики п ON з.id_поставщика = п.id
                    JOIN ингредиенты и ON з.id_ингредиента = и.id
                    JOIN сотрудники с ON з.id_сотрудника = с.id
                    WHERE з.id = @id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Purchase
                            {
                                Id = reader.GetInt32(0),
                                Quantity = reader.GetDecimal(1),
                                OrderDate = reader.GetDateTime(2),
                                DeliveryDate = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                                Status = reader.GetString(4),
                                SupplierId = reader.GetInt32(5),
                                Supplier = new Supplier
                                {
                                    Id = reader.GetInt32(5),
                                    Name = reader.GetString(6)
                                },
                                IngredientId = reader.GetInt32(7),
                                Ingredient = new Ingredient
                                {
                                    Id = reader.GetInt32(7),
                                    Name = reader.GetString(8)
                                },
                                EmployeeId = reader.GetInt32(9),
                                Employee = new Employee
                                {
                                    Id = reader.GetInt32(9),
                                    FirstName = reader.GetString(10),
                                    LastName = reader.GetString(11)
                                }
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}