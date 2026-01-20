using LMS.Domain.DTOs;

namespace LMS.Service.Interfaces;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequestDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto loginDto);
}
