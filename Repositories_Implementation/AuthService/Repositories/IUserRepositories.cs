using AuthService.Model;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Repositories
{
    public interface IUserRepositories
    {
        Task<UserModel> GetUserAsync(string email);
        Task<IdentityResult>CreateUserAsync(UserModel user, string password);
    }
}
