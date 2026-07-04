using MedVitals.Domain.Models;

namespace MedVitals.Application.Interfaces.IServices
{
    public interface ITokenService
    {
        string GenerateToken(AppUser user);
    }
}
