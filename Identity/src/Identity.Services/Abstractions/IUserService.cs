using Identity.Dto.Requests;
using Identity.Dto.Responses;

namespace Identity.Services.Abstractions
{
    public interface IUserService
    {
        Task<BaseResponseGeneric<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request);
        Task<BaseResponseGeneric<LoginResponseDto>> LoginAsync(LoginRequestDto request);
    }
}
