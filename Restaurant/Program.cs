using System;
using System.Threading.Tasks;
using Npgsql;
using static System.Net.Mime.MediaTypeNames;

namespace RestaurantCRUDTest
{
    class Program
    {
        private static string connectionString = "Host=localhost;Port=5432;Database=Restaurant;Username=postgres;Password=popa;";

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== ТЕСТИРОВАНИЕ CRUD ОПЕРАЦИЙ РЕСТОРАНА ===\n");

            try
            {
                // Тест подключения
                await TestConnection();

                // Тест операций с сотрудниками
                await TestEmployeeCRUD();

                // Тест операций с блюдами
                await TestDishCRUD();

                // Тест операций с заказами
                await TestOrderCRUD();

                // Тест операций с закупками
                await TestPurchaseCRUD();

                Console.WriteLine("\n✅ Все тесты завершены успешно!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        // ==================== СОТРУДНИКИ ====================
        static async Task TestEmployeeCRUD()
        {
            Console.WriteLine("\n=== ТЕСТ СОТРУДНИКОВ ===");

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // 1. CREATE - Создание сотрудника
                Console.WriteLine("\n1. CREATE - Создание сотрудника");
                int newEmployeeId = 0;

                var insertSql = @"
                    INSERT INTO сотрудники (имя, фамилия, логин, пароль, id_должности, присутствует, дата_найма)
                    VALUES (@имя, @фамилия, @логин, @пароль, @должность, true, CURRENT_DATE)
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(insertSql, connection))
                {
                    cmd.Parameters.AddWithValue("@имя", "Менеджер");
                    cmd.Parameters.AddWithValue("@фамилия", "Тестов");
                    cmd.Parameters.AddWithValue("@логин", "test.men");
                    cmd.Parameters.AddWithValue("@пароль", "men");
                    cmd.Parameters.AddWithValue("@должность", 3); // ID должности

                    newEmployeeId = (int)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Создан сотрудник с ID: {newEmployeeId}");
                }

                // 2. READ - Чтение сотрудника
                Console.WriteLine("\n2. READ - Чтение сотрудника");
                var selectSql = "SELECT id, имя, фамилия, логин FROM сотрудники WHERE id = @id";

                using (var cmd = new NpgsqlCommand(selectSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newEmployeeId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            Console.WriteLine($"ID: {reader.GetInt32(0)}");
                            Console.WriteLine($"Имя: {reader.GetString(1)}");
                            Console.WriteLine($"Фамилия: {reader.GetString(2)}");
                            Console.WriteLine($"Логин: {reader.GetString(3)}");
                        }
                    }
                }

                //cmd.Parameters.AddWithValue("@имя", "Офик");
                //cmd.Parameters.AddWithValue("@фамилия", "Тестов");
                //cmd.Parameters.AddWithValue("@логин", "test.ofik");
                //cmd.Parameters.AddWithValue("@пароль", "ofik");
                //cmd.Parameters.AddWithValue("@должность", 1);

                //cmd.Parameters.AddWithValue("@имя", "Повар");
                //cmd.Parameters.AddWithValue("@фамилия", "Тестов");
                //cmd.Parameters.AddWithValue("@логин", "test.povar");
                //cmd.Parameters.AddWithValue("@пароль", "povar");
                //cmd.Parameters.AddWithValue("@должность", 2);

                //// 3. UPDATE - Обновление сотрудника
                //Console.WriteLine("\n3. UPDATE - Обновление сотрудника");
                //var updateSql = "UPDATE сотрудники SET фамилия = @фамилия WHERE id = @id RETURNING фамилия";

                //using (var cmd = new NpgsqlCommand(updateSql, connection))
                //{
                //    cmd.Parameters.AddWithValue("@id", newEmployeeId);
                //    cmd.Parameters.AddWithValue("@фамилия", "Обновленов");

                //    var updatedSurname = (string)await cmd.ExecuteScalarAsync();
                //    Console.WriteLine($"✅ Фамилия обновлена на: {updatedSurname}");
                //}

                //// 4. DELETE - Удаление (деактивация) сотрудника
                //Console.WriteLine("\n4. DELETE - Деактивация сотрудника");
                //var deleteSql = "UPDATE сотрудники SET присутствует = false WHERE id = @id RETURNING присутствует";

                //using (var cmd = new NpgsqlCommand(deleteSql, connection))
                //{
                //    cmd.Parameters.AddWithValue("@id", newEmployeeId);

                //    var isActive = (bool)await cmd.ExecuteScalarAsync();
                //    Console.WriteLine($"✅ Сотрудник деактивирован. Присутствует: {isActive}");
                //}
            }
        }

        // ==================== БЛЮДА ====================
        static async Task TestDishCRUD()
        {
            Console.WriteLine("\n=== ТЕСТ БЛЮД ===");

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // 1. CREATE - Создание блюда
                Console.WriteLine("\n1. CREATE - Создание блюда");
                int newDishId = 0;

                var insertSql = @"
                    INSERT INTO блюда (название, цена, ""в наличии"", количество_продаж)
                    VALUES (@название, @цена, true, 0)
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(insertSql, connection))
                {
                    cmd.Parameters.AddWithValue("@название", "Тестовое блюдо");
                    cmd.Parameters.AddWithValue("@цена", 9.99m);

                    newDishId = (int)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Создано блюдо с ID: {newDishId}");
                }

                // 2. READ - Чтение блюда
                Console.WriteLine("\n2. READ - Чтение блюда");
                var selectSql = "SELECT id, название, цена, количество_продаж FROM блюда WHERE id = @id";

                using (var cmd = new NpgsqlCommand(selectSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newDishId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            Console.WriteLine($"ID: {reader.GetInt32(0)}");
                            Console.WriteLine($"Название: {reader.GetString(1)}");
                            Console.WriteLine($"Цена: {reader.GetDecimal(2)} ₽");
                            Console.WriteLine($"Продано: {reader.GetInt32(3)} шт.");
                        }
                    }
                }

                // 3. UPDATE - Обновление блюда
                Console.WriteLine("\n3. UPDATE - Обновление блюда");
                var updateSql = @"
                    UPDATE блюда 
                    SET цена = @цена, ""в наличии"" = @наличие 
                    WHERE id = @id 
                    RETURNING цена, ""в наличии""";

                using (var cmd = new NpgsqlCommand(updateSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newDishId);
                    cmd.Parameters.AddWithValue("@цена", 11.99m);
                    cmd.Parameters.AddWithValue("@наличие", false);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            Console.WriteLine($"✅ Цена обновлена: {reader.GetDecimal(0)} ₽");
                            Console.WriteLine($"✅ Наличие: {reader.GetBoolean(1)}");
                        }
                    }
                }

                // 4. DELETE - Удаление блюда
                Console.WriteLine("\n4. DELETE - Удаление блюда");
                var deleteSql = "DELETE FROM блюда WHERE id = @id RETURNING название";

                using (var cmd = new NpgsqlCommand(deleteSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newDishId);

                    var deletedName = (string)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Блюдо удалено: {deletedName}");
                }
            }
        }

        // ==================== ЗАКАЗЫ ====================
        static async Task TestOrderCRUD()
        {
            Console.WriteLine("\n=== ТЕСТ ЗАКАЗОВ ===");

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Сначала создадим тестовое блюдо для заказа
                int testDishId = await CreateTestDish(connection);
                int testEmployeeId = 1; // Предполагаем, что сотрудник с ID=1 существует

                // 1. CREATE - Создание заказа
                Console.WriteLine("\n1. CREATE - Создание заказа");
                int newOrderId = 0;

                var insertSql = @"
                    INSERT INTO заказы (номер_стола, id_сотрудника, id_блюда, количество, статус)
                    VALUES (@стол, @сотрудник, @блюдо, @количество, 'активен')
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(insertSql, connection))
                {
                    cmd.Parameters.AddWithValue("@стол", 5);
                    cmd.Parameters.AddWithValue("@сотрудник", testEmployeeId);
                    cmd.Parameters.AddWithValue("@блюдо", testDishId);
                    cmd.Parameters.AddWithValue("@количество", 2);

                    newOrderId = (int)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Создан заказ с ID: {newOrderId}");
                }

                // 2. READ - Чтение заказа
                Console.WriteLine("\n2. READ - Чтение заказа");
                var selectSql = @"
                    SELECT з.id, з.номер_стола, з.количество, з.статус, б.название
                    FROM заказы з
                    JOIN блюда б ON з.id_блюда = б.id
                    WHERE з.id = @id";

                using (var cmd = new NpgsqlCommand(selectSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newOrderId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            Console.WriteLine($"ID заказа: {reader.GetInt32(0)}");
                            Console.WriteLine($"Стол: {reader.GetInt32(1)}");
                            Console.WriteLine($"Количество: {reader.GetInt32(2)}");
                            Console.WriteLine($"Статус: {reader.GetString(3)}");
                            Console.WriteLine($"Блюдо: {reader.GetString(4)}");
                        }
                    }
                }

                // 3. UPDATE - Обновление заказа
                Console.WriteLine("\n3. UPDATE - Обновление статуса заказа");
                var updateSql = "UPDATE заказы SET статус = @статус WHERE id = @id RETURNING статус";

                using (var cmd = new NpgsqlCommand(updateSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newOrderId);
                    cmd.Parameters.AddWithValue("@статус", "готов");

                    var newStatus = (string)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Статус обновлен: {newStatus}");
                }

                // 4. DELETE - Удаление заказа
                Console.WriteLine("\n4. DELETE - Удаление заказа");
                var deleteSql = "DELETE FROM заказы WHERE id = @id RETURNING id";

                using (var cmd = new NpgsqlCommand(deleteSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newOrderId);

                    var deletedId = (int)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Заказ удален. ID: {deletedId}");
                }

                // Удаляем тестовое блюдо
                await DeleteTestDish(connection, testDishId);
            }
        }

        // ==================== ЗАКУПКИ ====================
        static async Task TestPurchaseCRUD()
        {
            Console.WriteLine("\n=== ТЕСТ ЗАКУПОК ===");

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Предполагаем, что поставщик с ID=1 и ингредиент с ID=1 существуют
                int testSupplierId = 1;
                int testIngredientId = 1;
                int testEmployeeId = 2; // Шеф-повар

                // 1. CREATE - Создание закупки
                Console.WriteLine("\n1. CREATE - Создание закупки");
                int newPurchaseId = 0;

                var insertSql = @"
                    INSERT INTO закупки (id_поставщика, id_ингредиента, id_сотрудника, количество, статус)
                    VALUES (@поставщик, @ингредиент, @сотрудник, @количество, 'заказано')
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(insertSql, connection))
                {
                    cmd.Parameters.AddWithValue("@поставщик", testSupplierId);
                    cmd.Parameters.AddWithValue("@ингредиент", testIngredientId);
                    cmd.Parameters.AddWithValue("@сотрудник", testEmployeeId);
                    cmd.Parameters.AddWithValue("@количество", 15.5m);

                    newPurchaseId = (int)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Создана закупка с ID: {newPurchaseId}");
                }

                // 2. READ - Чтение закупки
                Console.WriteLine("\n2. READ - Чтение закупки");
                var selectSql = @"
                    SELECT з.id, з.количество, з.статус, з.дата_заказа,
                           п.название as поставщик, и.название as ингредиент
                    FROM закупки з
                    JOIN поставщики п ON з.id_поставщика = п.id
                    JOIN ингредиенты и ON з.id_ингредиента = и.id
                    WHERE з.id = @id";

                using (var cmd = new NpgsqlCommand(selectSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newPurchaseId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            Console.WriteLine($"ID закупки: {reader.GetInt32(0)}");
                            Console.WriteLine($"Количество: {reader.GetDecimal(1)}");
                            Console.WriteLine($"Статус: {reader.GetString(2)}");
                            Console.WriteLine($"Дата заказа: {reader.GetDateTime(3):yyyy-MM-dd}");
                            Console.WriteLine($"Поставщик: {reader.GetString(4)}");
                            Console.WriteLine($"Ингредиент: {reader.GetString(5)}");
                        }
                    }
                }

                // 3. UPDATE - Обновление закупки
                Console.WriteLine("\n3. UPDATE - Обновление статуса закупки");
                var updateSql = @"
                    UPDATE закупки 
                    SET статус = @статус, дата_поставки = CURRENT_DATE 
                    WHERE id = @id 
                    RETURNING статус, дата_поставки";

                using (var cmd = new NpgsqlCommand(updateSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newPurchaseId);
                    cmd.Parameters.AddWithValue("@статус", "доставлено");

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            Console.WriteLine($"✅ Статус обновлен: {reader.GetString(0)}");
                            Console.WriteLine($"✅ Дата поставки: {reader.GetDateTime(1):yyyy-MM-dd}");
                        }
                    }
                }

                // 4. DELETE - Удаление закупки
                Console.WriteLine("\n4. DELETE - Удаление закупки");
                var deleteSql = "DELETE FROM закупки WHERE id = @id RETURNING id";

                using (var cmd = new NpgsqlCommand(deleteSql, connection))
                {
                    cmd.Parameters.AddWithValue("@id", newPurchaseId);

                    var deletedId = (int)await cmd.ExecuteScalarAsync();
                    Console.WriteLine($"✅ Закупка удалена. ID: {deletedId}");
                }
            }
        }

        // ==================== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ====================

        static async Task<int> CreateTestDish(NpgsqlConnection connection)
        {
            var sql = @"
                INSERT INTO блюда (название, цена, ""в наличии"", количество_продаж)
                VALUES ('Тестовое блюдо для заказа', 12.50, true, 0)
                RETURNING id";

            using (var cmd = new NpgsqlCommand(sql, connection))
            {
                return (int)await cmd.ExecuteScalarAsync();
            }
        }

        static async Task DeleteTestDish(NpgsqlConnection connection, int dishId)
        {
            var sql = "DELETE FROM блюда WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@id", dishId);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        static async Task TestConnection()
        {
            Console.WriteLine("=== ТЕСТ ПОДКЛЮЧЕНИЯ К БД ===");

            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                Console.WriteLine("✅ Подключение успешно!");

                // Проверяем версию PostgreSQL
                var versionCmd = new NpgsqlCommand("SELECT version()", connection);
                var version = (string)await versionCmd.ExecuteScalarAsync();
                Console.WriteLine($"Версия PostgreSQL: {version.Split(',')[0]}");
            }
        }
    }
}