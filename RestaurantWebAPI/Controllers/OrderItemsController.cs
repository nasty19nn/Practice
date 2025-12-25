using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Services;
using RestaurantConsoleApp.Models;
using System.Linq;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemsController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrderItemsController()
        {
            _orderService = new OrderService();
        }

        /// <summary>
        /// Получить все позиции заказов
        /// </summary>
        [HttpGet]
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
        /// Получить позиции заказа по ID заказа
        /// </summary>
        [HttpGet("order/{orderId}")]
        public IActionResult GetOrderItemsByOrderId(int orderId)
        {
            try
            {
                var orders = _orderService.GetAllOrdersWithItems();
                var order = orders.FirstOrDefault(o => o.Id == orderId);

                if (order == null)
                    return NotFound(new { message = $"Заказ с ID {orderId} не найден" });

                return Ok(order.OrderItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении позиций заказа: {ex.Message}" });
            }
        }

        /// <summary>
        /// Получить позиции по номеру стола
        /// </summary>
        [HttpGet("table/{tableNumber}")]
        public IActionResult GetOrderItemsByTable(int tableNumber)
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
        /// Получить позицию по ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetOrderItem(int id)
        {
            try
            {
                var orders = _orderService.GetAllOrdersWithItems();
                var item = orders.SelectMany(o => o.OrderItems)
                               .FirstOrDefault(i => i.Id == id);

                if (item == null)
                    return NotFound(new { message = $"Позиция заказа с ID {id} не найдена" });

                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении позиции заказа: {ex.Message}" });
            }
        }
    }
}