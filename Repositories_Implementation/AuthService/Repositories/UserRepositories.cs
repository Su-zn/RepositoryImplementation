using AuthService.Data;
using AuthService.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Repositories
{
    public class UserRepositories : IUserRepositories
    {
        private readonly UserManager<UserModel> _userManager;
        public UserRepositories(UserManager<UserModel> context) 
        {
            _userManager = context;
        }


        public async Task<UserModel?> GetUserAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<IdentityResult> CreateUserAsync(UserModel user , string password)
        {
            return await _userManager.CreateAsync(user, password);
        }
    }
}
