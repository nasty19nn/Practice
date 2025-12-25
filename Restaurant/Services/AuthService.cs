using Npgsql;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services
{
    public class AuthService
    {
        public Employee? Login(string login, string password)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    var sql = @"
                        SELECT 
                            с.id, с.имя, с.фамилия, с.логин, с.пароль, 
                            с.id_должности, с.присутствует, с.дата_найма,
                            д.название as должность_название
                        FROM сотрудники с
                        JOIN должности д ON с.id_должности = д.id
                        WHERE с.логин = @login 
                        AND с.пароль = @password
                        AND с.присутствует = true";

                    Console.WriteLine($"Отправляем SQL: {sql}");
                    Console.WriteLine($"Параметры: login={login}, password={password}");

                    using (var cmd = new NpgsqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                Console.WriteLine("Найден сотрудник!");
                            }
                            else
                            {
                                Console.WriteLine("Сотрудник не найден!");
                            }

                            if (reader.Read())
                            {
                                return new Employee
                                {
                                    Id = reader.GetInt32(0),
                                    FirstName = reader.GetString(1),
                                    LastName = reader.GetString(2),
                                    Login = reader.GetString(3),
                                    Password = reader.GetString(4),
                                    PositionId = reader.GetInt32(5),
                                    IsActive = reader.GetBoolean(6),
                                    HireDate = reader.GetDateTime(7),
                                    Position = new Position
                                    {
                                        Id = reader.GetInt32(5),
                                        Title = reader.GetString(8)
                                    }
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в методе Login: {ex.Message}");
                Console.WriteLine($"Детали: {ex.InnerException?.Message}");
            }

            return null;
        }

        public bool CanCreateOrders(int employeeId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                var sql = "SELECT может_создавать_заказы(@id)";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    return (bool)cmd.ExecuteScalar();
                }
            }
        }

        public bool CanCreatePurchases(int employeeId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                var sql = "SELECT может_создавать_закупки(@id)";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    return (bool)cmd.ExecuteScalar();
                }
            }
        }

        public bool CanViewAnalytics(int employeeId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                var sql = "SELECT может_смотреть_аналитику(@id)";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    return (bool)cmd.ExecuteScalar();
                }
            }
        }
    }
}