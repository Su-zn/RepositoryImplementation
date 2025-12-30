using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Repositories_Implementation.Models;

namespace Repositories_Implementation.Data
{
    public class ApplicationDbconnection : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbconnection(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
