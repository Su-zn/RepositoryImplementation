using Microsoft.AspNetCore.Identity;

namespace AuthService.Model
{
    public class UserModel : IdentityUser
    {
        public string FullName { get; set; }

    }
}
