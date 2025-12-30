using Microsoft.EntityFrameworkCore;
using Repositories_Implementation.Data;
using Repositories_Implementation.Models;

namespace Repositories_Implementation.Repositories
{
    public class EmployeeRepository : IEmpolyee
    {
        private readonly ApplicationDbconnection _db;
        public EmployeeRepository(ApplicationDbconnection db)
        {
            _db = db;
        }


        public async Task<Employee?> GetEmployeeById(Guid id) 
        {
            return await _db.Employees.FindAsync(id);
        }

        public async Task<Employee> CreateEmployee (Employee employee)
        {
            var Result = await _db.Employees.AddAsync(employee);
            await _db.SaveChangesAsync();
            return Result.Entity;
        }

        public async Task<List <Employee>> GetAllEmployee()
        {
            return await _db.Employees.ToListAsync();
        }

        public async Task <Employee?>UpdateEmployee( Employee employee)
        {
            _db.Employees.Update(employee);
            await _db.SaveChangesAsync();
            return employee;

        }

        public async Task<IEnumerable<Employee?>>SearchEmployee(string keyword)
        {
            return await _db.Employees
                .Where(e => EF.Functions.ILike(e.FirstName,$"%{keyword}%") || EF.Functions.ILike(e.LastName , $"%{keyword}%"))
                .ToListAsync();
        }

    }
}
