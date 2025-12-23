using System.Security.Claims;

namespace Pharmacy_system.Services
{
    public interface ITokenService
    {
        string GenerateToken(long userId, string email, IEnumerable<Claim>? additionalClaims = null);
    }
}
