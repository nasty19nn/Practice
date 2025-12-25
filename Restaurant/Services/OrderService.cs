using Npgsql;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services
{
    public class OrderService
    {
        // Создать заголовок заказа
        public int CreateOrderHeader(int tableNumber, int employeeId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    INSERT INTO заказы 
                    (номер_стола, id_сотрудника, статус) 
                    VALUES (@table, @emp, 'готовится')
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@table", tableNumber);
                    cmd.Parameters.AddWithValue("@emp", employeeId);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        // Добавить позицию в заказ
        public int AddOrderItem(int tableNumber, int dishId, int quantity)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    INSERT INTO заказ 
                    (номер_стола, id_блюда, количество) 
                    VALUES (@table, @dish, @qty)
                    RETURNING id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@table", tableNumber);
                    cmd.Parameters.AddWithValue("@dish", dishId);
                    cmd.Parameters.AddWithValue("@qty", quantity);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        // Создать полный заказ (заголовок + позиции)
        public int CreateFullOrder(int tableNumber, int employeeId, Dictionary<int, int> dishQuantities)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Создаем заголовок заказа
                        var orderId = CreateOrderHeader(tableNumber, employeeId);

                        // Добавляем позиции заказа
                        foreach (var item in dishQuantities)
                        {
                            var itemSql = @"
                                INSERT INTO заказ 
                                (номер_стола, id_блюда, количество) 
                                VALUES (@table, @dish, @qty)";

                            using (var cmd = new NpgsqlCommand(itemSql, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@table", tableNumber);
                                cmd.Parameters.AddWithValue("@dish", item.Key);
                                cmd.Parameters.AddWithValue("@qty", item.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Получить заказы с позициями для сотрудника
        public List<Order> GetMyOrdersWithItems(int employeeId)
        {
            var ordersDict = new Dictionary<int, Order>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    -- Получаем заголовки заказов
                    SELECT 
                        з.id, з.номер_стола, з.статус, з.дата_заказа,
                        с.id as сотрудник_id, с.имя, с.фамилия
                    FROM заказы з
                    JOIN сотрудники с ON з.id_сотрудника = с.id
                    WHERE з.id_сотрудника = @empId
                    ORDER BY з.дата_заказа DESC";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@empId", employeeId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var orderId = reader.GetInt32(0);

                            ordersDict[orderId] = new Order
                            {
                                Id = orderId,
                                TableNumber = reader.GetInt32(1),
                                Status = reader.GetString(2),
                                OrderDate = reader.GetDateTime(3),
                                EmployeeId = reader.GetInt32(4),
                                Employee = new Employee
                                {
                                    Id = reader.GetInt32(4),
                                    FirstName = reader.GetString(5),
                                    LastName = reader.GetString(6)
                                }
                            };
                        }
                    }
                }

                // Теперь получаем позиции для каждого заказа
                if (ordersDict.Any())
                {
                    var itemsSql = @"
                        SELECT 
                            з.номер_стола,
                            з.id_блюда, з.количество,
                            б.id as блюдо_id, б.название, б.цена
                        FROM заказ з
                        JOIN блюда б ON з.id_блюда = б.id
                        WHERE з.номер_стола IN (" + string.Join(",", ordersDict.Values.Select(o => o.TableNumber)) + @")
                        ORDER BY з.номер_стола";

                    using (var cmd = new NpgsqlCommand(itemsSql, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tableNumber = reader.GetInt32(0);

                            // Находим заказ по номеру стола
                            var order = ordersDict.Values.FirstOrDefault(o => o.TableNumber == tableNumber);
                            if (order != null)
                            {
                                order.OrderItems.Add(new OrderItem
                                {
                                    TableNumber = tableNumber,
                                    DishId = reader.GetInt32(1),
                                    Quantity = reader.GetInt32(2),
                                    Dish = new Dish
                                    {
                                        Id = reader.GetInt32(3),
                                        Name = reader.GetString(4),
                                        Price = reader.GetDecimal(5)
                                    }
                                });
                            }
                        }
                    }
                }
            }

            return ordersDict.Values.ToList();
        }

        // Получить все заказы
        public List<Order> GetAllOrdersWithItems()
        {
            var ordersDict = new Dictionary<int, Order>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        з.id, з.номер_стола, з.статус, з.дата_заказа,
                        с.id as сотрудник_id, с.имя, с.фамилия, с.логин
                    FROM заказы з
                    JOIN сотрудники с ON з.id_сотрудника = с.id
                    ORDER BY з.дата_заказа DESC";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var orderId = reader.GetInt32(0);

                        ordersDict[orderId] = new Order
                        {
                            Id = orderId,
                            TableNumber = reader.GetInt32(1),
                            Status = reader.GetString(2),
                            OrderDate = reader.GetDateTime(3),
                            EmployeeId = reader.GetInt32(4),
                            Employee = new Employee
                            {
                                Id = reader.GetInt32(4),
                                FirstName = reader.GetString(5),
                                LastName = reader.GetString(6),
                                Login = reader.GetString(7)
                            }
                        };
                    }
                }

                // Получаем позиции заказов
                if (ordersDict.Any())
                {
                    var itemsSql = @"
                        SELECT 
                            з.номер_стола,
                            з.id_блюда, з.количество,
                            б.id as блюдо_id, б.название, б.цена
                        FROM заказ з
                        JOIN блюда б ON з.id_блюда = б.id
                        WHERE з.номер_стола IN (" + string.Join(",", ordersDict.Values.Select(o => o.TableNumber)) + @")
                        ORDER BY з.номер_стола";

                    using (var cmd = new NpgsqlCommand(itemsSql, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var tableNumber = reader.GetInt32(0);
                            var order = ordersDict.Values.FirstOrDefault(o => o.TableNumber == tableNumber);
                            if (order != null)
                            {
                                order.OrderItems.Add(new OrderItem
                                {
                                    TableNumber = tableNumber,
                                    DishId = reader.GetInt32(1),
                                    Quantity = reader.GetInt32(2),
                                    Dish = new Dish
                                    {
                                        Id = reader.GetInt32(3),
                                        Name = reader.GetString(4),
                                        Price = reader.GetDecimal(5)
                                    }
                                });
                            }
                        }
                    }
                }
            }

            return ordersDict.Values.ToList();
        }
        // Обновить статус заказа с разной логикой для разных статусов
        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Получаем текущий статус заказа
                        string currentStatus = "";
                        int tableNumber = 0;

                        var getCurrentStatusSql = "SELECT статус, номер_стола FROM заказы WHERE id = @id";
                        using (var cmd = new NpgsqlCommand(getCurrentStatusSql, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", orderId);

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    transaction.Rollback();
                                    return false; // Заказ не найден
                                }

                                currentStatus = reader.GetString(0);
                                tableNumber = reader.GetInt32(1);
                            }
                        }

                        Console.WriteLine($"📝 Заказ {orderId}: текущий статус='{currentStatus}', новый статус='{newStatus}'");

                        // 2. Обновляем статус заказа
                        var updateSql = "UPDATE заказы SET статус = @status WHERE id = @id";
                        using (var cmd = new NpgsqlCommand(updateSql, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", orderId);
                            cmd.Parameters.AddWithValue("@status", newStatus);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. ЛОГИКА ПО СТАТУСАМ:

                        // 3.1 Если меняемся на "готов" (повар начал готовить) - списываем ингредиенты
                        if (newStatus.ToLower() == "готов" && currentStatus.ToLower() != "готов")
                        {
                            Console.WriteLine($"👨‍🍳 Статус 'готов' - списываем ингредиенты для стола {tableNumber}");

                            // Получаем все позиции заказа
                            var orderItems = new List<(int DishId, int Quantity)>();
                            var itemsSql = "SELECT id_блюда, количество FROM заказ WHERE номер_стола = @table";

                            using (var cmd = new NpgsqlCommand(itemsSql, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@table", tableNumber);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        int dishId = reader.GetInt32(0);
                                        int quantity = reader.GetInt32(1);
                                        orderItems.Add((dishId, quantity));
                                        Console.WriteLine($"  - Блюдо {dishId}: {quantity} порций");
                                    }
                                }
                            }

                            // Проверяем есть ли позиции в заказе
                            if (orderItems.Count == 0)
                            {
                                Console.WriteLine("⚠️ В заказе нет позиций для списания ингредиентов");
                            }
                            else
                            {
                                // Обрабатываем каждую позицию заказа для списания ингредиентов
                                foreach (var item in orderItems)
                                {
                                    int dishId = item.DishId;
                                    int quantity = item.Quantity;

                                    // Получаем рецепт блюда (ингредиенты)
                                    var recipeItems = new List<(int IngredientId, decimal Amount)>();
                                    var recipeSql = "SELECT id_ингредиента, расход_на_порцию FROM рецепты WHERE id_блюда = @dishId";

                                    using (var recipeCmd = new NpgsqlCommand(recipeSql, connection, transaction))
                                    {
                                        recipeCmd.Parameters.AddWithValue("@dishId", dishId);

                                        using (var recipeReader = recipeCmd.ExecuteReader())
                                        {
                                            while (recipeReader.Read())
                                            {
                                                int ingredientId = recipeReader.GetInt32(0);
                                                decimal ingredientAmount = recipeReader.GetDecimal(1);
                                                recipeItems.Add((ingredientId, ingredientAmount));
                                                Console.WriteLine($"    - Ингредиент {ingredientId}: {ingredientAmount} на порцию");
                                            }
                                        }
                                    }

                                    // Проверяем есть ли рецепт у блюда
                                    if (recipeItems.Count == 0)
                                    {
                                        Console.WriteLine($"⚠️ У блюда {dishId} нет рецепта (ингредиентов)");
                                    }
                                    else
                                    {
                                        // Списать каждый ингредиент
                                        foreach (var recipeItem in recipeItems)
                                        {
                                            int ingredientId = recipeItem.IngredientId;
                                            decimal ingredientAmount = recipeItem.Amount;

                                            // Рассчитываем общее количество ингредиента для всех порций
                                            decimal totalNeeded = ingredientAmount * quantity;

                                            Console.WriteLine($"    🧮 Ингредиент {ingredientId}: нужно {totalNeeded} (по {ingredientAmount} × {quantity} порций)");

                                            // Списать ингредиент со склада
                                            var deductSql = @"
                                        UPDATE ингредиенты 
                                        SET текущий_остаток = текущий_остаток - @needed
                                        WHERE id = @ingredientId
                                        AND текущий_остаток >= @needed";

                                            using (var deductCmd = new NpgsqlCommand(deductSql, connection, transaction))
                                            {
                                                deductCmd.Parameters.AddWithValue("@ingredientId", ingredientId);
                                                deductCmd.Parameters.AddWithValue("@needed", totalNeeded);
                                                int rowsAffected = deductCmd.ExecuteNonQuery();

                                                if (rowsAffected == 0)
                                                {
                                                    // Если недостаточно ингредиентов, откатываем транзакцию
                                                    transaction.Rollback();
                                                    string errorMsg = $"❌ Недостаточно ингредиента ID {ingredientId} на складе для приготовления блюда ID {dishId}";
                                                    Console.WriteLine(errorMsg);
                                                    throw new Exception(errorMsg);
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"    ✅ Списано {totalNeeded} ингредиента {ingredientId}");
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        // 3.2 Если меняемся на "оплачен" - увеличиваем счетчик продаж
                        else if (newStatus.ToLower() == "оплачен" && currentStatus.ToLower() != "оплачен")
                        {
                            Console.WriteLine($"💰 Статус 'оплачен' - увеличиваем счетчики продаж для стола {tableNumber}");

                            // Получаем все позиции заказа
                            var orderItems = new List<(int DishId, int Quantity)>();
                            var itemsSql = "SELECT id_блюда, количество FROM заказ WHERE номер_стола = @table";

                            using (var cmd = new NpgsqlCommand(itemsSql, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@table", tableNumber);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        int dishId = reader.GetInt32(0);
                                        int quantity = reader.GetInt32(1);
                                        orderItems.Add((dishId, quantity));
                                        Console.WriteLine($"  - Блюдо {dishId}: {quantity} порций для увеличения продаж");
                                    }
                                }
                            }

                            // Проверяем есть ли позиции в заказе
                            if (orderItems.Count == 0)
                            {
                                Console.WriteLine("⚠️ В заказе нет позиций для увеличения продаж");
                            }
                            else
                            {
                                // Увеличиваем количество продаж для каждого блюда
                                foreach (var item in orderItems)
                                {
                                    int dishId = item.DishId;
                                    int quantity = item.Quantity;

                                    // Сначала проверим текущее количество продаж
                                    var checkSql = "SELECT количество_продаж, название FROM блюда WHERE id = @dishId";
                                    int currentSales = 0;
                                    string dishName = "";

                                    using (var checkCmd = new NpgsqlCommand(checkSql, connection, transaction))
                                    {
                                        checkCmd.Parameters.AddWithValue("@dishId", dishId);

                                        using (var checkReader = checkCmd.ExecuteReader())
                                        {
                                            if (checkReader.Read())
                                            {
                                                currentSales = checkReader.GetInt32(0);
                                                dishName = checkReader.GetString(1);
                                            }
                                        }
                                    }

                                    Console.WriteLine($"  📊 Блюдо '{dishName}' (ID {dishId}): текущие продажи = {currentSales}, добавляем {quantity}");

                                    // Увеличиваем количество продаж для блюда
                                    var updateSalesSql = "UPDATE блюда SET количество_продаж = количество_продаж + @quantity WHERE id = @dishId";

                                    using (var updateCmd = new NpgsqlCommand(updateSalesSql, connection, transaction))
                                    {
                                        updateCmd.Parameters.AddWithValue("@dishId", dishId);
                                        updateCmd.Parameters.AddWithValue("@quantity", quantity);
                                        int rowsUpdated = updateCmd.ExecuteNonQuery();

                                        if (rowsUpdated > 0)
                                        {
                                            Console.WriteLine($"    ✅ Увеличено количество продаж блюда {dishId} на {quantity}");
                                        }
                                    }
                                }
                            }
                        }
                        // 3.3 Для других статусов просто логируем
                        else
                        {
                            Console.WriteLine($"🔄 Статус изменен с '{currentStatus}' на '{newStatus}' для заказа {orderId}");
                        }

                        transaction.Commit();
                        Console.WriteLine($"✅ Статус заказа {orderId} успешно изменен на '{newStatus}'");
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"❌ Ошибка при обновлении статуса заказа {orderId}: {ex.Message}");
                        Console.WriteLine($"❌ StackTrace: {ex.StackTrace}");
                        throw new Exception($"Ошибка при обновлении статуса заказа: {ex.Message}", ex);
                    }
                }
            }
        }

        //УДАЛЕНИЕ
        public bool DeleteOrder(int orderId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Получаем номер стола заказа
                        int tableNumber = 0;
                        var getTableSql = "SELECT номер_стола FROM заказы WHERE id = @id";
                        using (var getTableCmd = new NpgsqlCommand(getTableSql, connection, transaction))
                        {
                            getTableCmd.Parameters.AddWithValue("@id", orderId);
                            var result = getTableCmd.ExecuteScalar();
                            if (result == null)
                            {
                                transaction.Rollback();
                                return false; // Заказ не найден
                            }
                            tableNumber = (int)result;
                        }

                        // Удаляем позиции заказа (из таблицы заказ)
                        var deleteItemsSql = "DELETE FROM заказ WHERE номер_стола = @table";
                        using (var itemsCmd = new NpgsqlCommand(deleteItemsSql, connection, transaction))
                        {
                            itemsCmd.Parameters.AddWithValue("@table", tableNumber);
                            itemsCmd.ExecuteNonQuery();
                        }

                        // Удаляем сам заказ (из таблицы заказы)
                        var deleteOrderSql = "DELETE FROM заказы WHERE id = @id RETURNING id";
                        using (var orderCmd = new NpgsqlCommand(deleteOrderSql, connection, transaction))
                        {
                            orderCmd.Parameters.AddWithValue("@id", orderId);
                            var deletedId = orderCmd.ExecuteScalar();

                            if (deletedId != null)
                            {
                                transaction.Commit();
                                return true;
                            }
                        }

                        transaction.Rollback();
                        return false;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Получить заказы по номеру стола
        public List<OrderItem> GetOrderItemsByTable(int tableNumber)
        {
            var items = new List<OrderItem>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        з.id, з.id_блюда, з.количество,
                        б.название, б.цена
                    FROM заказ з
                    JOIN блюда б ON з.id_блюда = б.id
                    WHERE з.номер_стола = @table
                    ORDER BY з.id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@table", tableNumber);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new OrderItem
                            {
                                Id = reader.GetInt32(0),
                                TableNumber = tableNumber,
                                DishId = reader.GetInt32(1),
                                Quantity = reader.GetInt32(2),
                                Dish = new Dish
                                {
                                    Id = reader.GetInt32(1),
                                    Name = reader.GetString(3),
                                    Price = reader.GetDecimal(4)
                                }
                            });
                        }
                    }
                }
            }

            return items;
        }

        // Получить позиции заказа по ID заказа
        public List<OrderItem> GetOrderItemsByOrderId(int orderId)
        {
            var items = new List<OrderItem>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                // Сначала получаем номер стола заказа
                var tableNumber = 0;
                var getTableSql = "SELECT номер_стола FROM заказы WHERE id = @id";
                using (var getTableCmd = new NpgsqlCommand(getTableSql, connection))
                {
                    getTableCmd.Parameters.AddWithValue("@id", orderId);
                    var result = getTableCmd.ExecuteScalar();
                    if (result == null)
                        return items; // Заказ не найден

                    tableNumber = (int)result;
                }

                // Затем получаем позиции заказа по номеру стола
                var sql = @"
                    SELECT 
                        з.id, з.id_блюда, з.количество,
                        б.название, б.цена
                    FROM заказ з
                    JOIN блюда б ON з.id_блюда = б.id
                    WHERE з.номер_стола = @table
                    ORDER BY з.id";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@table", tableNumber);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new OrderItem
                            {
                                Id = reader.GetInt32(0),
                                TableNumber = tableNumber,
                                DishId = reader.GetInt32(1),
                                Quantity = reader.GetInt32(2),
                                Dish = new Dish
                                {
                                    Id = reader.GetInt32(1),
                                    Name = reader.GetString(3),
                                    Price = reader.GetDecimal(4)
                                }
                            });
                        }
                    }
                }
            }

            return items;
        }
    }
}