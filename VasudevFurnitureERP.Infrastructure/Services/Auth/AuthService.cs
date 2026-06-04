using Microsoft.EntityFrameworkCore;
using VasudevFurnitureERP.Application.DTOs.Auth.Request;
using VasudevFurnitureERP.Application.DTOs.Auth.Response;
using VasudevFurnitureERP.Application.Interfaces.Auth;
using VasudevFurnitureERP.Domain.Entities;
using VasudevFurnitureERP.Infrastructure.Data;

namespace VasudevFurnitureERP.Infrastructure.Services.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        AppDbContext context,
        IJwtTokenGenerator jwtTokenGenerator
    )
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        dto.Email = dto.Email.Trim().ToLower();
        dto.PhoneNumber = dto.PhoneNumber.Trim();

        var emailExists = await _context.Users
            .AnyAsync(x =>
                !x.IsDeleted &&
                x.Email.ToLower() == dto.Email
            );

        if (emailExists)
            throw new Exception("Email already exists");

        var phoneExists = await _context.Users
            .AnyAsync(x =>
                !x.IsDeleted &&
                x.PhoneNumber == dto.PhoneNumber
            );

        if (phoneExists)
            throw new Exception("Phone number already exists");

        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var isFirstUser = !_context.Users.Any();

        var roleName = isFirstUser ? "Admin" : "Staff";

        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == roleName);

        if (role == null)
            throw new Exception("Role not found");

        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Password = hashedPassword,

            RoleId = role.Id,

            IsActive = true,
            IsDeleted = false
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        user = await _context.Users
            .Include(x => x.Role)
            .FirstAsync(x => x.Id == user.Id);

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.Name
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var emailOrPhone = dto.EmailOrPhone.Trim().ToLower();

        var user = await _context.Users
            .Include(x => x.Role)
            .FirstOrDefaultAsync(x =>
                !x.IsDeleted &&
                (
                    x.Email.ToLower() == emailOrPhone ||
                    x.PhoneNumber == emailOrPhone
                )
            );

        if (user == null)
            throw new Exception("Invalid credentials");

        if (!user.IsActive)
            throw new Exception("Account is inactive");

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(
            dto.Password,
            user.Password
        );

        if (!isPasswordValid)
            throw new Exception("Invalid credentials");

        var token = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.Name
        };
    }
}