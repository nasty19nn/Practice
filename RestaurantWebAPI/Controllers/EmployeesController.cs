using Microsoft.AspNetCore.Mvc;
using RestaurantConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        // Статический список сотрудников для тестирования
        private static readonly List<Employee> _employees = new List<Employee>
        {
            new Employee
            {
                Id = 1,
                FirstName = "Анна",
                LastName = "Иванова",
                Login = "test.men",
                PositionId = 1,
                HireDate = DateTime.Now.AddYears(-1),
                IsActive = true,
                Position = new Position { Id = 1, Title = "Менеджер", Name = "Менеджер" }
            },
            new Employee
            {
                Id = 2,
                FirstName = "Петр",
                LastName = "Сидоров",
                Login = "test.povar",
                PositionId = 2,
                HireDate = DateTime.Now.AddYears(-2),
                IsActive = true,
                Position = new Position { Id = 2, Title = "Шеф-повар", Name = "Шеф-повар" }
            },
            new Employee
            {
                Id = 3,
                FirstName = "Мария",
                LastName = "Петрова",
                Login = "test.ofik",
                PositionId = 3,
                HireDate = DateTime.Now.AddYears(-1),
                IsActive = true,
                Position = new Position { Id = 3, Title = "Официант", Name = "Официант" }
            },
            new Employee
            {
                Id = 4,
                FirstName = "Иван",
                LastName = "Козлов",
                Login = "i.kozlov",
                PositionId = 4,
                HireDate = DateTime.Now.AddMonths(-6),
                IsActive = true,
                Position = new Position { Id = 4, Title = "Повар", Name = "Повар" }
            }
        };

        /// <summary>
        /// Получить всех сотрудников
        /// </summary>
        [HttpGet]
        public IActionResult GetEmployees()
        {
            return Ok(_employees);
        }

        /// <summary>
        /// Получить сотрудника по логину
        /// </summary>
        [HttpGet("by-login/{login}")]
        public IActionResult GetEmployeeByLogin(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return BadRequest(new { message = "Логин не может быть пустым" });

            var employee = _employees.FirstOrDefault(e =>
                e.Login != null && e.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase));

            if (employee == null)
                return NotFound(new { message = $"Сотрудник с логином '{login}' не найден" });

            return Ok(employee);
        }
    }
}