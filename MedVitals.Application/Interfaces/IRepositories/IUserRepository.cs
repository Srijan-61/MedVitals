using MedVitals.Domain.Models;
using System.Threading.Tasks;

namespace MedVitals.Application.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<AppUser?> GetByUsernameAsync(string username);
        Task CreateAsync(AppUser user);
        Task<bool> ExistsAsync(string username);
    }
}
