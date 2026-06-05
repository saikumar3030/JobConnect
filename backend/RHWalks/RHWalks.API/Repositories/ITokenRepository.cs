using Microsoft.AspNetCore.Identity;

namespace JobConnect.API.Repositories
{
    public interface ITokenRepository
    {
        string CreateJWTToken(IdentityUser user, List<string> roles);
    }
}
