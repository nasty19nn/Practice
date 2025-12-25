using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Services;
using System.Linq;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly SupplierService _supplierService;

        public SuppliersController()
        {
            _supplierService = new SupplierService();
        }

        /// <summary>
        /// Получить всех поставщиков
        /// </summary>
        [HttpGet]
        public IActionResult GetSuppliers()
        {
            try
            {
                var suppliers = _supplierService.GetAllSuppliers();
                return Ok(suppliers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении поставщиков: {ex.Message}", details = ex.StackTrace });
            }
        }

        /// <summary>
        /// Получить поставщика по ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetSupplier(int id)
        {
            try
            {
                var supplier = _supplierService.GetSupplierById(id);
                if (supplier == null)
                    return NotFound(new { message = $"Поставщик с ID {id} не найден" });

                return Ok(supplier);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Ошибка при получении поставщика: {ex.Message}" });
            }
        }

        /// <summary>
        /// Создать нового поставщика
        /// </summary>
        [HttpPost]
        public IActionResult CreateSupplier([FromBody] SupplierDto supplierDto)
        {
            try
            {
                if (supplierDto == null || string.IsNullOrEmpty(supplierDto.Name))
                    return BadRequest(new { message = "Название поставщика обязательно" });

                var supplierId = _supplierService.CreateSupplier(supplierDto.Name, supplierDto.Phone);
                return Ok(new { id = supplierId, message = "Поставщик создан успешно" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Ошибка при создании поставщика: {ex.Message}" });
            }
        }
    }

    public class SupplierDto
    {
        public string Name { get; set; }
        public string Phone { get; set; }
    }
}