using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GaragePro.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _context = context;
        _configuration = configuration;
    }

    public async Task<(bool Success, string Message, AuthResponse? Data, IEnumerable<string>? Errors)> RegisterAsync(RegisterRequest request)
    {
        var normalizedRole = NormalizeRole(request.Role);
        var emailExists = await _userManager.Users.AnyAsync(x => x.Email == request.Email);
        if (emailExists)
        {
            return (false, "A user with this email already exists.", null, new[] { "Email already exists." });
        }

        var appUser = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            AppRole = normalizedRole,
            PhoneNumber = request.PhoneNumber
        };

        await using var transaction = await _context.Database.BeginTransactionAsync();

        if (normalizedRole == "Customer")
        {
            var customer = new Customer
            {
                CustomerName = request.FullName,
                CustomerEmail = request.Email,
                CustomerPhone = request.PhoneNumber
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            appUser.CustomerId = customer.CustomerId;
        }
        else
        {
            var staff = new Staff
            {
                StaffName = request.FullName,
                StaffEmail = request.Email,
                StaffPhone = request.PhoneNumber,
                StaffRole = normalizedRole
            };

            _context.Staffs.Add(staff);
            await _context.SaveChangesAsync();
            appUser.StaffId = staff.StaffId;
        }

        var result = await _userManager.CreateAsync(appUser, request.Password);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            return (false, "Registration failed.", null, result.Errors.Select(x => x.Description));
        }

        if (!await _roleManager.RoleExistsAsync(normalizedRole))
        {
            await _roleManager.CreateAsync(new IdentityRole(normalizedRole));
        }

        await _userManager.AddToRoleAsync(appUser, normalizedRole);
        await transaction.CommitAsync();

        var authResponse = await BuildAuthResponseAsync(appUser);
        return (true, "User registered successfully.", authResponse, null);
    }

    public async Task<(bool Success, string Message, AuthResponse? Data)> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return (false, "Invalid email or password.", null);
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!result.Succeeded)
        {
            return (false, "Invalid email or password.", null);
        }

        var authResponse = await BuildAuthResponseAsync(user);
        return (true, "Login successful.", authResponse);
    }

    public async Task<(bool Success, string Message)> LogoutAsync()
    {
        await _signInManager.SignOutAsync();
        return (true, "Logout successful. Remove the bearer token from the client.");
    }

    private async Task<AuthResponse> BuildAuthResponseAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? user.AppRole;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Role, role)
        };

        if (user.CustomerId.HasValue)
        {
            claims.Add(new Claim("customerId", user.CustomerId.Value.ToString()));
        }

        if (user.StaffId.HasValue)
        {
            claims.Add(new Claim("staffId", user.StaffId.Value.ToString()));
        }

        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiryMinutes"]!));

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new AuthResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = role,
            CustomerId = user.CustomerId,
            StaffId = user.StaffId,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expires
        };
    }

    private static string NormalizeRole(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return "Customer";
        }

        return role.Trim().ToLower() switch
        {
            "admin" => "Admin",
            "staff" => "Staff",
            _ => "Customer"
        };
    }
}
