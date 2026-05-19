using System.Security.Claims;
using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GaragePro.Models;

namespace GaragePro.Controllers.System;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(IAuthService authService, UserManager<ApplicationUser> userManager)
    {
        _authService = authService;
        _userManager = userManager;
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(ApiResponse.Fail("Not authenticated."));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound(ApiResponse.Fail("User not found."));
        }

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(ApiResponse.Ok("Profile retrieved successfully.", new
        {
            userId = user.Id,
            fullName = user.FullName,
            email = user.Email,
            role = roles.FirstOrDefault() ?? user.AppRole,
            customerId = user.CustomerId,
            staffId = user.StaffId,
            phoneNumber = user.PhoneNumber
        }));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message, result.Errors));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        if (!result.Success)
        {
            return Unauthorized(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var result = await _authService.LogoutAsync();
        return Ok(ApiResponse.Ok(result.Message));
    }
}
