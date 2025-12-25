using Npgsql;

namespace RestaurantConsoleApp.Database
{
    public static class DatabaseConnection
    {
        private static string _connectionString =
            "Host=localhost;Port=5432;Database=Restaurant;Username=postgres;Password=popa;";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public static void SetConnectionString(string connectionString)
        {
            _connectionString = connectionString;
        }

        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    Console.WriteLine("✅ Подключение к базе данных успешно!");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка подключения: {ex.Message}");
                Console.WriteLine("Проверьте:");
                Console.WriteLine("1. Запущен ли PostgreSQL?");
                Console.WriteLine("2. Правильный ли логин и пароль?");
                Console.WriteLine("3. Существует ли база 'Restaurant'?");
                return false;
            }
        }
    }
}