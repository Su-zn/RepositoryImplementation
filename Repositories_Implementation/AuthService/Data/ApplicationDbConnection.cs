using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using AuthService.Model;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace AuthService.Data
{
    public class ApplicationDbContext: IdentityDbContext<UserModel>
    {
        public ApplicationDbContext(DbContextOptions options ):base(options) 
        {  
        }
    }
}
