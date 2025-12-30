using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Repositories_Implementation.Models;
using Repositories_Implementation.Services;
using Repositories_Implementation.Services.RedisCashing;
using System.Security.AccessControl;

namespace Repositories_Implementation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeServices _services;
        private readonly IRedisCaching _caching;
            public EmployeeController(IEmployeeServices services , IRedisCaching redis)
        {
            _services = services;
            _caching = redis;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDto dto)
        {
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber
            };
            var Result = await _services.CreateEmployee(employee);
            return Ok(Result);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult>GetEmployeeById(Guid id)
        {
            var cachkey = $"employee:{id}";
            var Caching = await _caching.GetEmployeeData<Employee>(cachkey);

            if(Caching != null)
            {
                return Ok(Caching);
            }

            var Result = await _services.GetEmployeeById(id);
            if(Result == null)
            {
                return NotFound();
            }

            await _caching.SetData(cachkey, Result);

            return Ok(Result);

        }

        [HttpGet("AllEmployee")]
        [EnableRateLimiting("fixed")]
        [Authorize]
        public async Task<IActionResult> GetAllEmployee() {
            var Result = await _services.GetAllEmployee();
            return Ok(Result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateEmployee(Guid id , [FromBody]UpdateEmployeeDto dto)
        {
            if(dto is null)
            {
                return BadRequest("Error");
            }
            var Result = await _services.UpdateEmployee(id , dto);
            if(Result is null)
            {
                return NotFound();
            }
            return Ok(Result);
        }
        [HttpGet("search")]
        [EnableRateLimiting("fixed")]
        public async Task<IActionResult> SearchEmployee([FromQuery] string keyword)
        {
            if (keyword == null)
            {
                return BadRequest("Keyword is required");
            }
            var Cache_Key = $"employee_search:{keyword.ToLower()}";
            var Cache_Data = await _caching.GetEmployeeData<IEnumerable<Employee>>(Cache_Key);

            if (Cache_Data != null)
            {
                return Ok(Cache_Data);
            }
            var result = await _services.SearchEmployee(keyword);
            await _caching.SetData(Cache_Key, result);
            return Ok(result);
        }
    }
}
