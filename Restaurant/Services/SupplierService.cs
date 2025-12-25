// RestaurantConsoleApp/Services/SupplierService.cs
using Npgsql;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services
{
    public class SupplierService
    {
        public List<Supplier> GetAllSuppliers()
        {
            var suppliers = new List<Supplier>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                // ИСПРАВЛЕНО: контактный_телефон вместо телефон
                var sql = @"
                    SELECT id, название, контактный_телефон 
                    FROM поставщики 
                    ORDER BY название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(new Supplier
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Phone = reader.IsDBNull(2) ? null : reader.GetString(2)
                        });
                    }
                }
            }
            return suppliers;
        }

        public Supplier? GetSupplierById(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                // ИСПРАВЛЕНО
                var sql = @"
                    SELECT id, название, контактный_телефон 
                    FROM поставщики 
                    WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Supplier
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Phone = reader.IsDBNull(2) ? null : reader.GetString(2)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public int CreateSupplier(string name, string phone)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                // ИСПРАВЛЕНО
                var sql = @"
                    INSERT INTO поставщики (название, контактный_телефон) 
                    VALUES (@name, @phone) 
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public bool UpdateSupplier(int id, string name, string phone)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                // ИСПРАВЛЕНО
                var sql = @"
                    UPDATE поставщики 
                    SET название = @name, контактный_телефон = @phone 
                    WHERE id = @id 
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);

                    return cmd.ExecuteScalar() != null;
                }
            }
        }

        public bool DeleteSupplier(int id)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    DELETE FROM поставщики 
                    WHERE id = @id 
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    return cmd.ExecuteScalar() != null;
                }
            }
        }
    }
}