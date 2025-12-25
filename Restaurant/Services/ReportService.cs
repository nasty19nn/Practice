using Npgsql;
using RestaurantConsoleApp.Database;
using RestaurantConsoleApp.Models;

namespace RestaurantConsoleApp.Services
{
    public class ReportService
    {
        /// <summary>
        /// Общая выручка (упрощенная версия без фильтров дат)
        /// </summary>
        public decimal GetTotalRevenue(DateTime? startDate = null, DateTime? endDate = null)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                Console.WriteLine("💰 Расчет выручки (упрощенный)...");

                // Просто считаем все оплаченные заказы
                var sql = @"
                    SELECT 
                        COALESCE(SUM(зп.количество * б.цена), 0) as общая_выручка,
                        COUNT(DISTINCT з.id) as количество_заказов
                    FROM заказы з
                    JOIN заказ зп ON з.номер_стола = зп.номер_стола
                    JOIN блюда б ON зп.id_блюда = б.id
                    WHERE з.статус = 'оплачен'";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal revenue = reader.GetDecimal(0);
                            int orderCount = reader.GetInt32(1);

                            Console.WriteLine($"💰 Найдено {orderCount} оплаченных заказов");
                            Console.WriteLine($"💰 Общая выручка: {revenue} ₽");

                            return revenue;
                        }
                    }
                }

                return 0;
            }
        }

        /// <summary>
        /// Получить самое популярное блюдо (ТОП-1)
        /// </summary>
        public Dish GetMostPopularDish()
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        б.id, 
                        б.название, 
                        б.цена, 
                        б.количество_продаж,
                        б.""в наличии"" as в_наличии
                    FROM блюда б
                    WHERE б.""в наличии"" = true
                    ORDER BY б.количество_продаж DESC
                    LIMIT 1";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Dish
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            SalesCount = reader.GetInt32(3),
                            InStock = reader.GetBoolean(4)
                        };
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Получить самое непопулярное блюдо (ТОП-1 с наименьшими продажами)
        /// </summary>
        public Dish GetLeastPopularDish()
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        б.id, 
                        б.название, 
                        б.цена, 
                        б.количество_продаж,
                        б.""в наличии"" as в_наличии
                    FROM блюда б
                    WHERE б.""в наличии"" = true
                      AND б.количество_продаж >= 0
                    ORDER BY б.количество_продаж ASC
                    LIMIT 1";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Dish
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            SalesCount = reader.GetInt32(3),
                            InStock = reader.GetBoolean(4)
                        };
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Получить список самых популярных блюд (ТОП-N)
        /// </summary>
        public List<Dish> GetMostPopularDishes(int limit = 15)
        {
            return GetDishesSortedByPopularity(descending: true, limit: limit);
        }

        /// <summary>
        /// Получить список самых непопулярных блюд (ТОП-N)
        /// </summary>
        public List<Dish> GetLeastPopularDishes(int limit = 15)
        {
            return GetDishesSortedByPopularity(descending: false, limit: limit);
        }

        /// <summary>
        /// Получить все блюда с сортировкой по популярности
        /// </summary>
        private List<Dish> GetDishesSortedByPopularity(bool descending = true, int? limit = null)
        {
            var dishes = new List<Dish>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        б.id, 
                        б.название, 
                        б.цена, 
                        б.количество_продаж,
                        б.""в наличии"" as в_наличии
                    FROM блюда б
                    WHERE б.""в наличии"" = true
                    ORDER BY б.количество_продаж " + (descending ? "DESC" : "ASC") + @"
                    " + (limit.HasValue ? "LIMIT @limit" : "");

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    if (limit.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@limit", limit.Value);
                    }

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
                                InStock = reader.GetBoolean(4)
                            });
                        }
                    }
                }
            }

            Console.WriteLine($"📊 Найдено {dishes.Count} блюд (сортировка: {(descending ? "по убыванию" : "по возрастанию")})");
            return dishes;
        }

        /// <summary>
        /// Получить все блюда отсортированные по популярности
        /// </summary>
        public List<Dish> GetAllDishesByPopularity(bool descending = true)
        {
            return GetDishesSortedByPopularity(descending);
        }

        /// <summary>
        /// Ингредиенты для пополнения
        /// </summary>
        public List<Ingredient> GetIngredientsToRestock()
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
                    WHERE текущий_остаток < минимальный_запас
                    ORDER BY (минимальный_запас - текущий_остаток) DESC";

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

        /// <summary>
        /// Блюда с 0 продаж
        /// </summary>
        public List<Dish> GetDishesWithZeroSales()
        {
            var dishes = new List<Dish>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        б.id, б.название, б.цена, б.количество_продаж
                    FROM блюда б
                    WHERE б.количество_продаж = 0
                    AND б.""в наличии"" = true
                    ORDER BY б.название";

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
                            SalesCount = reader.GetInt32(3)
                        });
                    }
                }
            }
            return dishes;
        }

        /// <summary>
        /// Отчет по продажам за период (по дням)
        /// </summary>
        public List<SalesReport> GetSalesReport(DateTime? startDate = null, DateTime? endDate = null)
        {
            var reports = new List<SalesReport>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        DATE(з.дата_заказа) as дата,
                        COUNT(DISTINCT з.id) as количество_заказов,
                        COALESCE(SUM(зп.количество * б.цена), 0) as выручка
                    FROM заказы з
                    JOIN заказ зп ON з.номер_стола = зп.номер_стола
                    JOIN блюда б ON зп.id_блюда = б.id
                    WHERE з.статус = 'оплачен'
                      AND (@startDate IS NULL OR з.дата_заказа >= @startDate)
                      AND (@endDate IS NULL OR з.дата_заказа <= @endDate)
                    GROUP BY DATE(з.дата_заказа)
                    ORDER BY DATE(з.дата_заказа) DESC
                    LIMIT 30";

                using (var cmd = new NpgsqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@startDate", startDate ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@endDate", endDate ?? (object)DBNull.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reports.Add(new SalesReport
                            {
                                Date = reader.GetDateTime(0),
                                OrderCount = reader.GetInt32(1),
                                Revenue = reader.GetDecimal(2)
                            });
                        }
                    }
                }
            }
            return reports;
        }

        /// <summary>
        /// Продажи по сотрудникам
        /// </summary>
        public List<EmployeeSales> GetEmployeeSales()
        {
            var employeeSales = new List<EmployeeSales>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        с.id,
                        с.имя,
                        с.фамилия,
                        COUNT(DISTINCT з.id) as количество_заказов,
                        COALESCE(SUM(зп.количество * б.цена), 0) as выручка
                    FROM сотрудники с
                    JOIN заказы з ON с.id = з.id_сотрудника
                    JOIN заказ зп ON з.номер_стола = зп.номер_стола
                    JOIN блюда б ON зп.id_блюда = б.id
                    WHERE з.статус = 'оплачен'
                    GROUP BY с.id, с.имя, с.фамилия
                    ORDER BY выручка DESC";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employeeSales.Add(new EmployeeSales
                        {
                            EmployeeId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            OrderCount = reader.GetInt32(3),
                            Revenue = reader.GetDecimal(4)
                        });
                    }
                }
            }
            return employeeSales;
        }

        /// <summary>
        /// Проверка текущего состояния продаж (для отладки)
        /// </summary>
        public List<DishSalesInfo> GetDishesSalesInfo()
        {
            var info = new List<DishSalesInfo>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                var sql = @"
                    SELECT 
                        б.id, 
                        б.название, 
                        б.цена, 
                        б.количество_продаж,
                        (SELECT COUNT(*) FROM заказ з WHERE з.id_блюда = б.id) as упоминаний_в_заказах,
                        (SELECT SUM(з.количество) FROM заказ з WHERE з.id_блюда = б.id) as всего_заказано
                    FROM блюда б
                    ORDER BY б.количество_продаж DESC, б.название";

                using (var cmd = new NpgsqlCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        info.Add(new DishSalesInfo
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2),
                            SalesCount = reader.GetInt32(3),
                            OrderMentions = reader.GetInt32(4),
                            TotalOrdered = reader.IsDBNull(5) ? 0 : reader.GetInt32(5)
                        });
                    }
                }
            }
            return info;
        }
    }

    // Дополнительные классы для отчетов
    public class SalesReport
    {
        public DateTime Date { get; set; }
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class EmployeeSales
    {
        public int EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class DishSalesInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int SalesCount { get; set; }
        public int OrderMentions { get; set; }
        public int TotalOrdered { get; set; }
    }
}