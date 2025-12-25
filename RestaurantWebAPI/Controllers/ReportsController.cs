using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Models;
using RestaurantConsoleApp.Services;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController()
        {
            _reportService = new ReportService();
        }

        /// <summary>
        /// Общая выручка за период
        /// </summary>
        [HttpGet("revenue")]
        public IActionResult GetTotalRevenue(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var revenue = _reportService.GetTotalRevenue(startDate, endDate);
            return Ok(new
            {
                TotalRevenue = revenue,
                TotalRevenueFormatted = $"{revenue:C}",
                StartDate = startDate?.ToString("yyyy-MM-dd"),
                EndDate = endDate?.ToString("yyyy-MM-dd")
            });
        }

        /// <summary>
        /// Получить самое популярное блюдо (ТОП-1)
        /// </summary>
        [HttpGet("dishes/most-popular/single")]
        public IActionResult GetMostPopularDish()
        {
            var dish = _reportService.GetMostPopularDish();

            if (dish == null)
            {
                return Ok(new
                {
                    Message = "Нет доступных блюд в наличии",
                    Found = false
                });
            }

            return Ok(new
            {
                Found = true,
                Dish = new
                {
                    dish.Id,
                    dish.Name,
                    dish.Price,
                    PriceFormatted = $"{dish.Price:C}",
                    dish.SalesCount,
                    Revenue = dish.Price * dish.SalesCount,
                    RevenueFormatted = $"{dish.Price * dish.SalesCount:C}",
                    dish.InStock,
                    Status = "Самое популярное блюдо",
                    Rank = 1
                }
            });
        }

        /// <summary>
        /// Получить самое непопулярное блюдо (ТОП-1)
        /// </summary>
        [HttpGet("dishes/least-popular/single")]
        public IActionResult GetLeastPopularDish()
        {
            var dish = _reportService.GetLeastPopularDish();

            if (dish == null)
            {
                return Ok(new
                {
                    Message = "Нет доступных блюд в наличии",
                    Found = false
                });
            }

            return Ok(new
            {
                Found = true,
                Dish = new
                {
                    dish.Id,
                    dish.Name,
                    dish.Price,
                    PriceFormatted = $"{dish.Price:C}",
                    dish.SalesCount,
                    Revenue = dish.Price * dish.SalesCount,
                    RevenueFormatted = $"{dish.Price * dish.SalesCount:C}",
                    dish.InStock,
                    Status = "Самое непопулярное блюдо",
                    Rank = 1
                }
            });
        }

        /// <summary>
        /// Все блюда отсортированные по популярности (по умолчанию самые популярные)
        /// </summary>
        [HttpGet("dishes/popularity")]
        public IActionResult GetDishesByPopularity(
            [FromQuery] bool descending = true,
            [FromQuery] int? limit = null,
            [FromQuery] bool showAll = false)
        {
            List<Dish> dishes;

            if (showAll)
            {
                // Показать все блюда с сортировкой
                dishes = _reportService.GetAllDishesByPopularity(descending);
            }
            else if (limit.HasValue && limit.Value > 0)
            {
                // Показать ограниченное количество
                dishes = descending
                    ? _reportService.GetMostPopularDishes(limit.Value)
                    : _reportService.GetLeastPopularDishes(limit.Value);
            }
            else
            {
                // По умолчанию - 15 самых популярных
                dishes = _reportService.GetMostPopularDishes(15);
            }

            var response = dishes.Select((d, index) => new
            {
                d.Id,
                d.Name,
                d.Price,
                PriceFormatted = $"{d.Price:C}",
                SalesCount = d.SalesCount,
                Revenue = d.Price * d.SalesCount,
                RevenueFormatted = $"{d.Price * d.SalesCount:C}",
                d.InStock,
                Status = d.InStock ? "В наличии" : "Нет в наличии",
                Rank = index + 1
            }).ToList();

            return Ok(new
            {
                Sorting = descending ? "descending" : "ascending",
                Limit = limit,
                ShowAll = showAll,
                TotalCount = response.Count,
                TotalSales = response.Sum(d => d.SalesCount),
                TotalRevenue = response.Sum(d => d.Revenue),
                TotalRevenueFormatted = $"{response.Sum(d => d.Revenue):C}",
                Dishes = response
            });
        }

        /// <summary>
        /// Самые популярные блюда (ТОП-N)
        /// </summary>
        [HttpGet("dishes/most-popular")]
        public IActionResult GetMostPopularDishes([FromQuery] int limit = 15)
        {
            var dishes = _reportService.GetMostPopularDishes(limit);

            var response = dishes.Select((d, index) => new
            {
                d.Id,
                d.Name,
                d.Price,
                PriceFormatted = $"{d.Price:C}",
                SalesCount = d.SalesCount,
                Revenue = d.Price * d.SalesCount,
                RevenueFormatted = $"{d.Price * d.SalesCount:C}",
                d.InStock,
                Status = d.InStock ? "В наличии" : "Нет в наличии",
                Rank = index + 1
            }).ToList();

            return Ok(new
            {
                MaxSalesCount = dishes.Any() ? dishes.Max(d => d.SalesCount) : 0,
                MinSalesCount = dishes.Any() ? dishes.Min(d => d.SalesCount) : 0,
                Count = dishes.Count,
                Limit = limit,
                TotalSales = response.Sum(d => d.SalesCount),
                TotalRevenue = response.Sum(d => d.Revenue),
                TotalRevenueFormatted = $"{response.Sum(d => d.Revenue):C}",
                Dishes = response
            });
        }

        /// <summary>
        /// Самые непопулярные блюда (ТОП-N)
        /// </summary>
        [HttpGet("dishes/least-popular")]
        public IActionResult GetLeastPopularDishes([FromQuery] int limit = 15)
        {
            var dishes = _reportService.GetLeastPopularDishes(limit);

            var response = dishes.Select((d, index) => new
            {
                d.Id,
                d.Name,
                d.Price,
                PriceFormatted = $"{d.Price:C}",
                SalesCount = d.SalesCount,
                Revenue = d.Price * d.SalesCount,
                RevenueFormatted = $"{d.Price * d.SalesCount:C}",
                d.InStock,
                Status = d.InStock ? "В наличии" : "Нет в наличии",
                Rank = index + 1
            }).ToList();

            return Ok(new
            {
                MaxSalesCount = dishes.Any() ? dishes.Max(d => d.SalesCount) : 0,
                MinSalesCount = dishes.Any() ? dishes.Min(d => d.SalesCount) : 0,
                Count = dishes.Count,
                Limit = limit,
                TotalSales = response.Sum(d => d.SalesCount),
                TotalRevenue = response.Sum(d => d.Revenue),
                TotalRevenueFormatted = $"{response.Sum(d => d.Revenue):C}",
                Dishes = response
            });
        }

        /// <summary>
        /// Ингредиенты для пополнения
        /// </summary>
        [HttpGet("ingredients/restock")]
        public IActionResult GetIngredientsToRestock()
        {
            var ingredients = _reportService.GetIngredientsToRestock();
            return Ok(ingredients.Select(i => new
            {
                i.Id,
                i.Name,
                i.Unit,
                CurrentStock = i.CurrentStock,
                MinStock = i.MinStock,
                NeededAmount = i.MinStock - i.CurrentStock,
                Status = "Требуется пополнение"
            }));
        }

        /// <summary>
        /// Блюда с 0 продаж (только доступные)
        /// </summary>
        [HttpGet("dishes/zero-sales")]
        public IActionResult GetDishesWithZeroSales()
        {
            var dishes = _reportService.GetDishesWithZeroSales();
            return Ok(new
            {
                Count = dishes.Count,
                Dishes = dishes.Select((d, index) => new
                {
                    d.Id,
                    d.Name,
                    d.Price,
                    PriceFormatted = $"{d.Price:C}",
                    d.SalesCount,
                    Status = "Нет продаж",
                    IsAvailable = true,
                    Rank = index + 1
                })
            });
        }

        /// <summary>
        /// Отчет по продажам по дням
        /// </summary>
        [HttpGet("sales")]
        public IActionResult GetSalesReport(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var report = _reportService.GetSalesReport(startDate, endDate);
            return Ok(report.Select(r => new
            {
                Date = r.Date.ToString("yyyy-MM-dd"),
                DateFormatted = r.Date.ToString("dd.MM.yyyy"),
                r.OrderCount,
                r.Revenue,
                RevenueFormatted = $"{r.Revenue:C}",
                AverageOrder = r.OrderCount > 0 ? r.Revenue / r.OrderCount : 0,
                AverageOrderFormatted = r.OrderCount > 0 ? $"{(r.Revenue / r.OrderCount):C}" : "$0.00"
            }));
        }

        /// <summary>
        /// Продажи по сотрудникам
        /// </summary>
        [HttpGet("employees/sales")]
        public IActionResult GetEmployeeSales()
        {
            var report = _reportService.GetEmployeeSales();
            return Ok(report.Select(r => new
            {
                r.EmployeeId,
                EmployeeName = $"{r.FirstName} {r.LastName}",
                r.OrderCount,
                r.Revenue,
                RevenueFormatted = $"{r.Revenue:C}",
                AverageOrder = r.OrderCount > 0 ? r.Revenue / r.OrderCount : 0,
                AverageOrderFormatted = r.OrderCount > 0 ? $"{(r.Revenue / r.OrderCount):C}" : "$0.00"
            }));
        }

        /// <summary>
        /// Тест: проверка текущего состояния продаж (для отладки)
        /// </summary>
        [HttpGet("test/sales")]
        public IActionResult TestSalesCount()
        {
            try
            {
                var info = _reportService.GetDishesSalesInfo();

                return Ok(new
                {
                    TotalDishes = info.Count,
                    DishesWithSales = info.Count(d => d.SalesCount > 0),
                    DishesWithZeroSales = info.Count(d => d.SalesCount == 0),
                    TotalSalesCount = info.Sum(d => d.SalesCount),
                    TotalOrdered = info.Sum(d => d.TotalOrdered),
                    TotalOrderMentions = info.Sum(d => d.OrderMentions),
                    Dishes = info.Select(d => new
                    {
                        d.Id,
                        d.Name,
                        d.Price,
                        d.SalesCount,
                        d.OrderMentions,
                        d.TotalOrdered,
                        Status = d.SalesCount > 0 ? "Есть продажи" : "Нет продаж"
                    })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка: {ex.Message}" });
            }
        }
    }
}