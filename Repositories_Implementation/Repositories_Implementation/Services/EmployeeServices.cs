using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Repositories_Implementation.Models;
using Repositories_Implementation.Repositories;

namespace Repositories_Implementation.Services
{
    public class EmployeeServices : IEmployeeServices
    {
        private readonly IEmpolyee _Employee;
        public EmployeeServices(IEmpolyee Employeerepo) 
        {
            _Employee = Employeerepo;

        }
        public async Task<Employee?> GetEmployeeById(Guid id) 
        {
            var Result = await _Employee.GetEmployeeById(id);
            return Result;
        }

        public async Task<Employee> CreateEmployee(Employee employee) 
        {
            var Result = await _Employee.CreateEmployee(employee);
            return Result;
        }

        public async Task<List<Employee>> GetAllEmployee()
        {
            return await _Employee.GetAllEmployee();
        }

        public async Task<Employee?>UpdateEmployee(Guid id, UpdateEmployeeDto dto )
        {
            var data = await _Employee.GetEmployeeById(id);
            if(data is null)
            {
                return null;
            }
            data.FirstName = dto.FirstName ?? data.FirstName;
            data.LastName = dto.LastName ?? data.LastName;
            data.Address = dto.Address ?? data.Address;
            data.PhoneNumber = dto.PhoneNumber ?? data.PhoneNumber;

            return await _Employee.UpdateEmployee(data);
        }

        public async Task<IEnumerable<Employee>> SearchEmployee(string keyword)
        {
            var data = await _Employee.SearchEmployee(keyword);
            return data;
        }

    }
}
