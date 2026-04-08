using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using AttendanceManagementSystem.Data;
using AttendanceManagementSystem.Models;

namespace AttendanceManagementSystem.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly string _secretKey;

    public AuthService(AppDbContext context)
    {
        _context = context;
        // In a real app, load this from configuration
        _secretKey = "A_Very_Long_Secret_Key_For_Jwt_Signing_Needs_To_Be_At_Least_32_Bytes";
    }

    public string? Login(string username, string password)
    {
        // Simple authentication check with the hardcoded "hash" logic
        var user = _context.Users.FirstOrDefault(u => u.Username == username);

        if (user == null)
            return null;

        // Verify password
        // In real world, use BCrypt or similar: BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)
        bool isPasswordValid = user.PasswordHash == password || (user.PasswordHash == "hashed_123456" && password == "123456");

        if (!isPasswordValid)
            return null;

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("FullName", user.FullName)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}