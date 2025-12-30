using Repositories_Implementation.Models;

namespace Repositories_Implementation.Repositories
{
    public interface IEmpolyee
    {
        Task<Employee> GetEmployeeById(Guid id);
        Task<Employee> CreateEmployee(Employee employee);
        Task<List<Employee>>GetAllEmployee();
        Task<Employee?> UpdateEmployee(Employee employee);

        Task<IEnumerable<Employee>> SearchEmployee(string keyword);
    }
}
