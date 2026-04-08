using Microsoft.AspNetCore.Mvc;
using AttendanceManagementSystem.Data;
using AttendanceManagementSystem.Models;
using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AttendanceManagementSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AttendanceController(AppDbContext dbContext) : ControllerBase
{
    private const string CompanyIp = "197.52.50.48";

    private static string? ExtractClientIp(HttpContext httpContext)
    {
        var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        var clientIp = !string.IsNullOrWhiteSpace(forwardedFor)
            ? forwardedFor.Split(',').FirstOrDefault()?.Trim()
            : httpContext.Connection.RemoteIpAddress?.ToString();

        if (string.IsNullOrWhiteSpace(clientIp))
        {
            return null;
        }

        if (clientIp.StartsWith("::ffff:", StringComparison.OrdinalIgnoreCase))
        {
            clientIp = clientIp["::ffff:".Length..];
        }

        return clientIp;
    }

    private Guid GetUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdStr, out var userId) ? userId : Guid.Empty;
    }

    [HttpGet("CurrentState")]
    public IActionResult CurrentState()
    {
        var userId = GetUserId();
        var openShift = dbContext.AttendanceRecords
            .OrderByDescending(r => r.Timestamp)
            .FirstOrDefault(r => r.UserId == userId && r.CheckInTime != null && r.CheckOutTime == null);

        if (openShift != null)
        {
            return Ok(new
            {
                state = openShift.CurrentBreakStartTime != null ? "OnBreak" : "ClockedIn",
                checkInTime = openShift.CheckInTime,
                currentBreakStartTime = openShift.CurrentBreakStartTime,
                totalBreakHours = openShift.TotalBreakHours
            });
        }
        return Ok(new { state = "NotClockedIn" });
    }

    [HttpPost("ClockIn")]
    public IActionResult ClockIn([FromBody] ClockInRequest request)
    {
        try
        {
            var userId = GetUserId();
            var employeeName = User.FindFirst("FullName")?.Value ?? "Unknown";

            var openShift = dbContext.AttendanceRecords.FirstOrDefault(r => r.UserId == userId && r.CheckOutTime == null);
            if (openShift != null) return BadRequest(new { message = "You have an open shift. Please check out first." });

            double distance = 0;
            bool isSuccessful = true;

            if (string.Equals(request.WorkMode, "Office", StringComparison.OrdinalIgnoreCase))
            {
                var clientIp = ExtractClientIp(HttpContext);
                distance = 0;
                isSuccessful = string.Equals(clientIp, CompanyIp, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(clientIp, "::1", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(clientIp, "127.0.0.1", StringComparison.OrdinalIgnoreCase);

                if (!isSuccessful)
                {
                    return BadRequest(new { message = "You must be connected to the company network (Office Wi-Fi) to clock in as 'Office'." });
                }
            }

            var record = new AttendanceRecord
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                EmployeeName = employeeName,
                Timestamp = DateTime.UtcNow,
                CheckInTime = DateTime.UtcNow,
                Latitude = request.UserLat,
                Longitude = request.UserLng,
                DistanceToOffice = distance,
                IsSuccessful = isSuccessful,
                WorkMode = request.WorkMode,
                Comments = request.Comments
            };

            dbContext.AttendanceRecords.Add(record);
            dbContext.SaveChanges();
            return Ok(new { message = "Clock-in successful" });
        }
        catch (Exception ex) { return StatusCode(500, new { message = "Internal error.", details = ex.Message }); }
    }

    [HttpPost("CheckOut")]
    public IActionResult CheckOut([FromBody] CheckOutRequest request)
    {
        var userId = GetUserId();
        var record = dbContext.AttendanceRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault(r => r.UserId == userId && r.CheckOutTime == null);
        if (record == null) return BadRequest(new { message = "No active shift found." });

        if (record.CurrentBreakStartTime != null)
        {
            record.TotalBreakHours += (DateTime.UtcNow - record.CurrentBreakStartTime.Value).TotalHours;
            record.CurrentBreakStartTime = null;
        }

        record.CheckOutTime = DateTime.UtcNow;
        var workSpan = record.CheckOutTime.Value - record.CheckInTime.Value;
        record.TotalWorkingHours = workSpan.TotalHours - record.TotalBreakHours;

        var ts = TimeSpan.FromHours(record.TotalWorkingHours.Value);
        dbContext.SaveChanges();

        return Ok(new { message = "Check-out successful.", formattedTime = $"{(int)ts.TotalHours} hours {ts.Minutes} minutes {ts.Seconds} seconds" });
    }

    [HttpPost("PauseBreak")]
    public IActionResult PauseBreak()
    {
        var record = dbContext.AttendanceRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault(r => r.UserId == GetUserId() && r.CheckOutTime == null);
        if (record == null || record.CurrentBreakStartTime != null) return BadRequest(new { message = "Action not allowed." });
        record.CurrentBreakStartTime = DateTime.UtcNow;
        dbContext.SaveChanges();
        return Ok(new { message = "Break started." });
    }

    [HttpPost("ResumeBreak")]
    public IActionResult ResumeBreak()
    {
        var record = dbContext.AttendanceRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault(r => r.UserId == GetUserId() && r.CheckOutTime == null);
        if (record == null || record.CurrentBreakStartTime == null) return BadRequest(new { message = "No active break." });
        record.TotalBreakHours += (DateTime.UtcNow - record.CurrentBreakStartTime.Value).TotalHours;
        record.CurrentBreakStartTime = null;
        dbContext.SaveChanges();
        return Ok(new { message = "Break ended." });
    }

    [HttpGet("MyHistory")]
    public IActionResult MyHistory([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var userId = GetUserId();
        var start = (startDate ?? DateTime.UtcNow.AddDays(-30)).Date;
        var end = (endDate ?? DateTime.UtcNow).Date;
        var records = dbContext.AttendanceRecords.Where(r => r.UserId == userId && r.Timestamp.Date >= start && r.Timestamp.Date <= end)
            .OrderByDescending(r => r.Timestamp).ToList();
        return Ok(records);
    }
}

public class ClockInRequest { public string WorkMode { get; set; } = ""; public double UserLat { get; set; } public double UserLng { get; set; } public string? Comments { get; set; } }
public class CheckOutRequest { public double UserLat { get; set; } public double UserLng { get; set; } }