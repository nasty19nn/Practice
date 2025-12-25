using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Services;
using RestaurantWebAPI.DTOs;
using System.Security.Claims;

namespace RestaurantWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PurchaseController : ControllerBase
    {
        private readonly PurchaseService _purchaseService;
        private readonly ILogger<PurchaseController> _logger;

        public PurchaseController(PurchaseService purchaseService, ILogger<PurchaseController> logger)
        {
            _purchaseService = purchaseService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPurchases()
        {
            try
            {
                _logger.LogInformation("Получение всех закупок");
                var purchases = _purchaseService.GetAllPurchases();
                return Ok(purchases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении закупок");
                return StatusCode(500, new { message = "Ошибка при получении данных", error = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPurchase(int id)
        {
            try
            {
                _logger.LogInformation("Получение закупки с ID {Id}", id);
                var purchase = _purchaseService.GetPurchaseById(id);

                if (purchase == null)
                    return NotFound(new { message = $"Закупка с ID {id} не найдена" });

                return Ok(purchase);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении закупки");
                return StatusCode(500, new { message = "Ошибка при получении данных", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreatePurchase([FromBody] PurchaseDto purchaseDto)
        {
            try
            {
                _logger.LogInformation("Получен запрос на создание закупки: {@PurchaseDto}", purchaseDto);

                // Получаем ID сотрудника из токена
                var employeeIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                int employeeId;

                if (employeeIdClaim == null || !int.TryParse(employeeIdClaim.Value, out employeeId))
                {
                    // Для отладки: если нет в токене, пробуем из заголовка или используем 1
                    if (Request.Headers.TryGetValue("X-Employee-Id", out var headerValue))
                    {
                        if (!int.TryParse(headerValue, out employeeId))
                        {
                            _logger.LogWarning("ID сотрудника не найден. Используется ID=1 для теста");
                            employeeId = 1; // Для тестирования
                        }
                    }
                    else
                    {
                        _logger.LogWarning("ID сотрудника не найден. Используется ID=1 для теста");
                        employeeId = 1; // Для тестирования
                    }
                }

                _logger.LogInformation("Создание закупки: SupplierId={SupplierId}, IngredientId={IngredientId}, Quantity={Quantity}, EmployeeId={EmployeeId}",
                    purchaseDto.SupplierId, purchaseDto.IngredientId, purchaseDto.Quantity, employeeId);

                var purchaseId = _purchaseService.CreatePurchase(
                    purchaseDto.SupplierId,
                    purchaseDto.IngredientId,
                    employeeId,
                    purchaseDto.Quantity
                );

                _logger.LogInformation("Закупка создана с ID {PurchaseId}", purchaseId);

                // Получаем созданную закупку
                var createdPurchase = _purchaseService.GetPurchaseById(purchaseId);

                return Ok(new
                {
                    message = "Закупка успешно создана",
                    purchase = createdPurchase
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Некорректные данные для создания закупки");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании закупки");
                return StatusCode(500, new { message = "Ошибка при создании закупки", error = ex.Message });
            }
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdatePurchaseStatus(int id, [FromBody] UpdatePurchaseStatusDto statusDto)
        {
            try
            {
                if (statusDto == null || string.IsNullOrEmpty(statusDto.Status))
                {
                    return BadRequest(new { message = "Статус не указан" });
                }

                _logger.LogInformation("Обновление статуса закупки {PurchaseId} на {Status}", id, statusDto.Status);

                // Проверяем существование закупки
                var existingPurchase = _purchaseService.GetPurchaseById(id);
                if (existingPurchase == null)
                    return NotFound(new { message = $"Закупка с ID {id} не найдена" });

                // Обновляем статус
                var success = _purchaseService.UpdatePurchaseStatus(id, statusDto.Status);

                if (!success)
                    return BadRequest(new { message = "Не удалось обновить статус" });

                // Возвращаем обновленную закупку
                var updatedPurchase = _purchaseService.GetPurchaseById(id);

                _logger.LogInformation("Статус закупки {PurchaseId} успешно обновлен", id);

                return Ok(new
                {
                    message = "Статус успешно обновлен",
                    purchase = updatedPurchase
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении статуса закупки");
                return StatusCode(500, new { message = "Ошибка при обновлении статуса", error = ex.Message });
            }
        }

        // Метод для тестирования авторизации
        [HttpGet("test-auth")]
        public IActionResult TestAuth()
        {
            var userClaims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();

            return Ok(new
            {
                message = "Авторизация успешна!",
                isAuthenticated = User.Identity?.IsAuthenticated ?? false,
                user = User.Identity?.Name,
                userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                claims = userClaims
            });
        }
    }
}