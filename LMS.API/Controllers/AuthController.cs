using LMS.API.Models;
using LMS.Domain.DTOs;
using LMS.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto dto)
    {
        await _authService.RegisterAsync(dto);

        return Ok(ApiResponse<string>.SuccessResponse("User registered successfully"));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);

        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result));
    }
}