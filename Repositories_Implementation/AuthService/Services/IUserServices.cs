using AuthService.Model;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Services
{
    public interface IUserServices
    {
        Task<IdentityResult> RegisterUser(RegisterUserDto registerUserDto);
        Task<string?>LoginUser(LoginUserDto loginUserDto);
    }
}
