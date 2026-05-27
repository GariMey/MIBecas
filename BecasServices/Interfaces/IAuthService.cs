using System.Threading.Tasks;
using BecasDTOs.Auth;
using BecasDTOs.Common;

namespace BecasServices.Interfaces
{
    public interface IAuthService
    {
        Task<ResponseDto<AuthResponseDto>> LoginAsync(LoginDto loginDto);
        Task<ResponseDto<AuthResponseDto>> RegisterAsync(RegisterDto registerDto);
        Task<ResponseDto<AuthResponseDto>> SetupAdminAsync();
    }
}