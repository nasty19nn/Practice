using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Models;
using RestaurantConsoleApp.Services;
using RestaurantWebAPI.DTOs;
using System.Linq;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly DishService _dishService;

        public OrdersController()
        {
            _orderService = new OrderService();
            _dishService = new DishService();
        }

        /// <summary>
        /// Получить все заказы с позициями
        /// </summary>
        [HttpGet]
        public IActionResult GetOrders()
        {
            try
            {
                var orders = _orderService.GetAllOrdersWithItems();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении заказов: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить заказ по ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            try
            {
                var orders = _orderService.GetAllOrdersWithItems();
                var order = orders.FirstOrDefault(o => o.Id == id);

                if (order == null)
                    return NotFound(new { message = $"Заказ с ID {id} не найден" });

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении заказа: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить позиции заказа по номеру стола
        /// </summary>
        [HttpGet("table/{tableNumber}")]
        public IActionResult GetTableOrders(int tableNumber)
        {
            try
            {
                var items = _orderService.GetOrderItemsByTable(tableNumber);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении заказов стола: {ex.Message}" });
            }
        }

        /// <summary>
        /// Создать новый заказ
        /// </summary>
        [HttpPost]
        public IActionResult CreateOrder([FromBody] OrderDto orderDto, [FromHeader(Name = "X-Employee-Id")] int employeeId)
        {
            try
            {
                if (orderDto == null)
                    return BadRequest(new { message = "Нет данных для заказа" });

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (orderDto.Items == null || !orderDto.Items.Any())
                    return BadRequest(new { message = "Заказ должен содержать хотя бы одно блюдо" });

                // Проверка доступности блюд
                var unavailableDishes = new List<string>();
                foreach (var item in orderDto.Items)
                {
                    var dish = _dishService.GetDishById(item.DishId);
                    if (dish == null)
                        unavailableDishes.Add($"Блюдо ID {item.DishId} не найдено");
                    else if (!dish.IsAvailable)
                        unavailableDishes.Add($"Блюдо '{dish.Name}' недоступно");
                }

                if (unavailableDishes.Any())
                    return BadRequest(new
                    {
                        message = "Некоторые блюда недоступны",
                        details = unavailableDishes
                    });

                // Преобразуем список блюд в словарь для метода создания
                var dishQuantities = orderDto.Items.ToDictionary(
                    item => item.DishId,
                    item => item.Quantity
                );

                // Создание заказа
                var orderId = _orderService.CreateFullOrder(orderDto.TableNumber, employeeId, dishQuantities);

                return Ok(new
                {
                    success = true,
                    message = "Заказ создан",
                    orderId = orderId,
                    tableNumber = orderDto.TableNumber
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Ошибка при создании заказа: {ex.Message}" });
            }
        }

        /// <summary>
        /// Обновить статус заказа
        /// </summary>
        [HttpPatch("{id}/status")]
        public IActionResult UpdateOrderStatus(int id, [FromBody] UpdateStatusDto statusDto)
        {
            try
            {
                if (statusDto == null)
                    return BadRequest(new { message = "Статус не указан" });

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var success = _orderService.UpdateOrderStatus(id, statusDto.Status);

                if (!success)
                    return NotFound(new { message = $"Заказ с ID {id} не найден" });

                return Ok(new
                {
                    success = true,
                    message = $"Статус заказа обновлен: {statusDto.Status}"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Ошибка при обновлении статуса: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить позиции заказа по ID заказа
        /// </summary>
        [HttpGet("{id}/items")]
        public IActionResult GetOrderItems(int id)
        {
            try
            {
                var items = _orderService.GetOrderItemsByOrderId(id);

                if (items == null || !items.Any())
                    return NotFound(new { message = $"Позиции заказа с ID {id} не найдены" });

                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении позиций заказа: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить все позиции всех заказов
        /// </summary>
        [HttpGet("items/all")]
        public IActionResult GetAllOrderItems()
        {
            try
            {
                var orders = _orderService.GetAllOrdersWithItems();
                var allItems = orders.SelectMany(o => o.OrderItems).ToList();
                return Ok(allItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении позиций заказа: {ex.Message}" });
            }
        }

        /// <summary>
        /// УДАЛИТЬ ЗАКАЗ
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id, [FromHeader(Name = "X-Employee-Id")] int? employeeId)
        {
            try
            {
                // Удаление заказа
                var success = _orderService.DeleteOrder(id);

                if (!success)
                    return NotFound(new { message = $"Заказ с ID {id} не найден" });

                return Ok(new
                {
                    success = true,
                    message = $"Заказ #{id} успешно удален"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при удалении заказа: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить заказы сотрудника
        /// </summary>
        [HttpGet("employee/{employeeId}")]
        public IActionResult GetEmployeeOrders(int employeeId)
        {
            try
            {
                var orders = _orderService.GetMyOrdersWithItems(employeeId);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении заказов сотрудника: {ex.Message}" });
            }
        }
    }
}