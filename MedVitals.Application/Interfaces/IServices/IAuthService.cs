using MedVitals.Application.DTOs;
using System.Threading.Tasks;

namespace MedVitals.Application.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto dto);
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto dto);
    }
}
