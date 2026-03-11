using Dormitory.Domain.Models;

namespace Dormitory.Domain.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}
