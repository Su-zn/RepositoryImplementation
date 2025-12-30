using AuthService.Model;
using AuthService.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Services
{
    public class UserServices: IUserServices
    {
        private readonly IUserRepositories _userRepositories;
        private readonly IConfiguration _config;
        public UserServices(IUserRepositories userRepositories , IConfiguration config) {
            _userRepositories = userRepositories;
            _config = config;
        }

        public async Task<IdentityResult>RegisterUser(RegisterUserDto dto)
        {
            var Result = await _userRepositories.GetUserAsync(dto.Email);
            if(Result != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "User Exists",
                    Description = $"{dto.Email}" + "Already exists"
                });
            }

            var User = new UserModel
            {
                FullName = dto.FullName,
                UserName = dto.UserName,
                Email = dto.Email
            };

            return await _userRepositories.CreateUserAsync(User, dto.Password);
             

        }

        public async Task<string?> LoginUser(LoginUserDto dto)
        {
            var User = await _userRepositories.GetUserAsync(dto.Email);
            if(User is null)
            {
                return null;
               

            }

            var Hashing = new PasswordHasher<UserModel>();
            var HashingResults= Hashing.VerifyHashedPassword(User , User.PasswordHash!, dto.Password);
            if(HashingResults == PasswordVerificationResult.Failed)
            {
                return null;
            }

            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokendeceptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier , User.Id.ToString()),
                    new Claim(ClaimTypes.Name , User.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256)
            };
            var token = tokenHandler.CreateToken(tokendeceptor);
            return tokenHandler.WriteToken(token);


        }


    }
}
