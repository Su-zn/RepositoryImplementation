using Repositories_Implementation.Models;

namespace Repositories_Implementation.Services
{
    public interface IEmployeeServices
    {
        Task<Employee> GetEmployeeById(Guid id);
        Task<Employee> CreateEmployee(Employee employee);

        Task<List<Employee>> GetAllEmployee();

        Task<Employee?> UpdateEmployee(Guid id , UpdateEmployeeDto dto);

        Task<IEnumerable<Employee>> SearchEmployee(string keyword);
    }
}
