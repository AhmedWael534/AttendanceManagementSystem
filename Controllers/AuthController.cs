using Microsoft.AspNetCore.Mvc;
using AttendanceManagementSystem.Services;
using AttendanceManagementSystem.Data;
using System.Linq;
using System.Collections.Concurrent;
using System;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AttendanceManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AuthService authService, AppDbContext dbContext, EmailService emailService) : ControllerBase
{
    private static readonly ConcurrentDictionary<string, (string Code, DateTime Expiry)> _verificationCodes = new();

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Invalid login request.");
        }

        var token = authService.Login(request.Username, request.Password);

        if (token == null)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        return Ok(new { token });
    }

    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        var users = dbContext.Users
            .Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                u.Role
            })
            .ToList();

        return Ok(users);
    }
    [Authorize]
    [HttpPost("ChangePassword")]
    public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
            return BadRequest("Invalid request.");

        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var user = dbContext.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
            return NotFound("User not found.");

        // Hardcoded check based on AuthService dummy logic
        bool isPasswordValid = request.CurrentPassword == "123456" || request.CurrentPassword == user.PasswordHash;

        if (!isPasswordValid)
            return BadRequest("Incorrect current password.");

        // In real app, hash it: BCrypt.HashPassword(request.NewPassword)
        user.PasswordHash = request.NewPassword;
        dbContext.SaveChanges();

        return Ok(new { message = "Password updated successfully." });
    }

    [HttpPost("SendVerificationCode")]
    public IActionResult SendVerificationCode([FromBody] SendCodeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest(new { message = "Email is required." });

        var user = dbContext.Users.FirstOrDefault(u => u.Username.ToLower() == request.Email.ToLower());
        if (user == null)
            return NotFound(new { message = "Email not found." });

        var code = new Random().Next(100000, 999999).ToString();
        var expiry = DateTime.UtcNow.AddMinutes(15);
        _verificationCodes.AddOrUpdate(request.Email.ToLower(), (code, expiry), (k, v) => (code, expiry));

        // Email sending logic
        bool isSent = emailService.SendEmail(request.Email, "Password Reset Code", $"Your verification code is: {code}");

        if (!isSent)
        {
            // if failed to send email, remove the code from cache to prevent confusion
            _verificationCodes.TryRemove(request.Email.ToLower(), out _);
            return BadRequest(new { message = "Failed to send email. The server might be blocking SMTP port 587." });
        }

        return Ok(new { message = "Verification code sent to your email." });
    }

    [HttpPost("ResetPassword")]
    public IActionResult ResetPassword([FromBody] ResetPasswordRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.NewPassword))
            return BadRequest(new { message = "Invalid request." });

        if (request.NewPassword != request.ConfirmNewPassword)
            return BadRequest(new { message = "Passwords do not match." });

        var emailKey = request.Email.ToLower();
        if (!_verificationCodes.TryGetValue(emailKey, out var cacheEntry))
            return BadRequest(new { message = "Invalid or expired verification code." });

        if (DateTime.UtcNow > cacheEntry.Expiry)
        {
            _verificationCodes.TryRemove(emailKey, out _);
            return BadRequest(new { message = "Verification code expired." });
        }

        if (cacheEntry.Code != request.Code)
            return BadRequest(new { message = "Invalid verification code." });

        var user = dbContext.Users.FirstOrDefault(u => u.Username.ToLower() == emailKey);
        if (user == null) return NotFound(new { message = "User not found." });

        user.PasswordHash = request.NewPassword;
        dbContext.SaveChanges();

        _verificationCodes.TryRemove(emailKey, out _);

        return Ok(new { message = "Password reset successfully." });
    }
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class SendCodeRequest
{
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}