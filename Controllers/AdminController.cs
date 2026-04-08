using System;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AttendanceManagementSystem.Data;
using AttendanceManagementSystem.Models;

namespace AttendanceManagementSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AdminController(AppDbContext dbContext) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPut("ChangeUserRole/{userId}")]
    public IActionResult ChangeUserRole(Guid userId, [FromBody] string newRole)
    {
        var normalizedRole = (newRole ?? string.Empty).Trim();
        var validRoles = new[] { "SuperAdmin", "Admin", "Employee" };

        if (!validRoles.Contains(normalizedRole, StringComparer.OrdinalIgnoreCase))
            return BadRequest(new { message = "Invalid role specified." });

        normalizedRole = validRoles.First(r => string.Equals(r, normalizedRole, StringComparison.OrdinalIgnoreCase));

        var user = dbContext.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
            return NotFound(new { message = "User not found." });

        var requestingUserIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(requestingUserIdStr, out var requestingUserId))
            return Forbid();

        var requestingUser = dbContext.Users.FirstOrDefault(u => u.Id == requestingUserId);
        if (requestingUser == null)
            return Forbid();

        var requestingUserIsSuperAdmin = requestingUser.IsSuperAdmin;
        var assigningSuperAdmin = string.Equals(normalizedRole, "SuperAdmin", StringComparison.OrdinalIgnoreCase);
        var demotingSuperAdmin = user.IsSuperAdmin && !assigningSuperAdmin;

        if (assigningSuperAdmin && !requestingUserIsSuperAdmin)
            return Forbid();

        if (user.IsSuperAdmin && !requestingUserIsSuperAdmin)
            return Forbid();

        if (demotingSuperAdmin && userId == requestingUserId)
        {
            var superAdminCount = dbContext.Users.Count(u => u.IsSuperAdmin);
            if (superAdminCount <= 1)
            {
                return BadRequest(new { message = "You are the only SuperAdmin in the system. You must promote another user to SuperAdmin before demoting yourself." });
            }
        }

        if (assigningSuperAdmin)
        {
            user.IsSuperAdmin = true;
            user.Role = "Admin";
        }
        else
        {
            user.IsSuperAdmin = false;
            user.Role = normalizedRole;
        }

        dbContext.SaveChanges();

        return Ok(new { message = $"User role updated successfully." });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("DashboardAnalytics")]
    public IActionResult DashboardAnalytics([FromQuery] List<Guid> userIds, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] int? dayOfWeek, [FromQuery] string? workMode, [FromQuery] bool? outsideHours)
    {
        try
        {
            var recordsQuery = dbContext.AttendanceRecords.AsQueryable();
            var tasksQuery = dbContext.TodoTasks.AsQueryable();

            if (userIds != null && userIds.Any())
            {
                recordsQuery = recordsQuery.Where(r => userIds.Contains(r.UserId));
                tasksQuery = tasksQuery.Where(t => userIds.Contains(t.UserId));
            }

            if (startDate.HasValue)
            {
                var sDate = startDate.Value.Date;
                recordsQuery = recordsQuery.Where(r => r.Timestamp.Date >= sDate);
                tasksQuery = tasksQuery.Where(t => t.Date.Date >= sDate);
            }

            if (endDate.HasValue)
            {
                var eDate = endDate.Value.Date;
                recordsQuery = recordsQuery.Where(r => r.Timestamp.Date <= eDate);
                tasksQuery = tasksQuery.Where(t => t.Date.Date <= eDate);
            }

            if (!startDate.HasValue && !endDate.HasValue)
            {
                var targetDate = DateTime.UtcNow.Date;
                recordsQuery = recordsQuery.Where(r => r.CheckInTime != null ? r.CheckInTime.Value.Date == targetDate : r.Timestamp.Date == targetDate);
                tasksQuery = tasksQuery.Where(t => t.Date.Date == targetDate);
            }

            if (!string.IsNullOrEmpty(workMode) && workMode != "All")
            {
                recordsQuery = recordsQuery.Where(r => r.WorkMode == workMode);
            }

            var records = recordsQuery.OrderBy(r => r.Timestamp).ToList();
            var tasks = tasksQuery.ToList();

            if (dayOfWeek.HasValue)
            {
                var targetDay = (DayOfWeek)dayOfWeek.Value;
                records = records.Where(r => r.Timestamp.DayOfWeek == targetDay).ToList();
                tasks = tasks.Where(t => t.Date.DayOfWeek == targetDay).ToList();
            }

            if (outsideHours.HasValue && outsideHours.Value)
            {
                records = records.Where(r =>
                    (r.CheckInTime.HasValue && (r.CheckInTime.Value.AddHours(2).TimeOfDay < new TimeSpan(9, 0, 0))) ||
                    (r.CheckOutTime.HasValue && (r.CheckOutTime.Value.AddHours(2).TimeOfDay > new TimeSpan(17, 0, 0)))
                ).ToList();
            }

            // Stats
            var totalHours = records.Sum(r => r.TotalWorkingHours ?? 0);
            var averageHours = 0.0;
            var highestEmp = "N/A";

            var empGroups = records.GroupBy(r => r.EmployeeName).Select(g => new { Name = g.Key, Total = g.Sum(r => r.TotalWorkingHours ?? 0), UserId = g.First().UserId }).ToList();
            if (empGroups.Any())
            {
                averageHours = empGroups.Average(g => g.Total);
                highestEmp = empGroups.OrderByDescending(g => g.Total).First().Name;
            }

            // Efficiency Ranking
            var efficiencyRankingTemp = empGroups.Select(emp => {
                var empTasks = tasks.Where(t => t.UserId == emp.UserId).ToList();
                var totalTasks = empTasks.Count;
                var completedTasks = empTasks.Count(t => t.Status == "Completed");

                var empRecords = records.Where(r => r.UserId == emp.UserId).ToList();
                var distinctDays = empRecords.Select(r => (r.CheckInTime ?? r.Timestamp).Date).Distinct().Count();
                var expectedHours = distinctDays * 8.0;

                var actualHours = emp.Total;
                var efficiency = expectedHours > 0 ? (actualHours / expectedHours) * 100 : 0;
                if (efficiency > 100) efficiency = 100;
                efficiency = Math.Round(efficiency, 2);

                return new { 
                    UserId = emp.UserId, 
                    EmployeeName = emp.Name, 
                    TotalTasks = totalTasks, 
                    CompletedTasks = completedTasks, 
                    Efficiency = efficiency 
                };
            }).ToList();

            var allCompletedTasks = efficiencyRankingTemp.Sum(e => e.CompletedTasks);
            var totalEfficiencySum = efficiencyRankingTemp.Sum(e => e.Efficiency);
            var empWithTasksCount = efficiencyRankingTemp.Count;

            var efficiencyRanking = efficiencyRankingTemp.OrderByDescending(e => e.Efficiency).Cast<object>().ToList();

            var averageEfficiency = empWithTasksCount > 0 ? Math.Round(totalEfficiencySum / empWithTasksCount, 2) : 0;

            // Line Chart: Total Hours Logged Over Time
            var lineChartData = records.GroupBy(r => (r.CheckInTime ?? r.Timestamp).Date)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    TotalHours = Math.Round(g.Sum(r => r.TotalWorkingHours ?? 0), 2)
                }).ToList();

            // Multi-Ring Donut Chart
            var officeCount = records.Count(r => r.WorkMode == "Office");
            var wfhCount = records.Count(r => r.WorkMode == "WFH");
            var okCount = records.Count(r => r.IsSuccessful);
            var outOfRangeCount = records.Count(r => !r.IsSuccessful);

            // Daily Attendance Records
            var tableRecords = records.OrderByDescending(r => r.CheckInTime ?? r.Timestamp).Select(r => new
            {
                r.Id,
                r.EmployeeName,
                r.WorkMode,
                r.CheckInTime,
                r.CheckOutTime,
                r.TotalWorkingHours,
                r.IsSuccessful
            }).ToList();

            return Ok(new
            {
                Stats = new
                {
                    TotalCompanyHours = Math.Round(totalHours, 2),
                    AverageHoursPerEmployee = Math.Round(averageHours, 2),
                    TotalCompletedTasks = allCompletedTasks,
                    AverageEfficiency = averageEfficiency
                },
                LineChart = lineChartData,
                DonutChart = new { Office = officeCount, WFH = wfhCount, OK = okCount, OutOfRange = outOfRangeCount },
                TableRecords = tableRecords,
                EfficiencyRanking = efficiencyRanking,
                Tasks = tasks.Where(t => t.Status == "Completed").Select(t => new { 
                    t.Id, 
                    t.AttendanceRecordId, 
                    t.TaskDescription, 
                    ActualStartTime = t.ActualStartTime.HasValue ? t.ActualStartTime.Value.ToString(@"hh\:mm") : null, 
                    ActualEndTime = t.ActualEndTime.HasValue ? t.ActualEndTime.Value.ToString(@"hh\:mm") : null, 
                    Duration = t.Duration.HasValue ? t.Duration.Value.ToString(@"hh\:mm") : null, 
                    t.TaskDetails 
                }).ToList()
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while generating analytics.", details = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("UserAnalytics/{userId}")]
    public IActionResult UserAnalytics(Guid userId)
    {
        var records = dbContext.AttendanceRecords
            .Where(r => r.UserId == userId)
            .ToList();

        var totalDaysWorked = records.Count;
        var totalHoursLogged = records.Sum(r => r.TotalWorkingHours ?? 0);
        var comments = records
            .Where(r => !string.IsNullOrWhiteSpace(r.Comments))
            .Select(r => r.Comments)
            .ToList();

        return Ok(new
        {
            TotalDaysWorked = totalDaysWorked,
            TotalHoursLogged = Math.Round(totalHoursLogged, 2),
            Comments = comments
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("UserRecordsAndTasks")]
    public IActionResult UserRecordsAndTasks([FromQuery] Guid userId, [FromQuery] DateTime date)
    {
        var records = dbContext.AttendanceRecords.Where(r => r.UserId == userId && r.Timestamp.Date == date.Date).ToList();
        var tasks = dbContext.TodoTasks.Where(t => t.UserId == userId && t.Date.Date == date.Date).ToList();
        return Ok(new { records, tasks });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("ExportAttendanceCsv")]
    public IActionResult ExportAttendanceCsv([FromQuery] string? userIds, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] int? dayOfWeek, [FromQuery] string? workMode, [FromQuery] bool? outsideHours)
    {
        try
        {
            var query = dbContext.AttendanceRecords.AsQueryable();

            if (!string.IsNullOrEmpty(userIds))
            {
                var idList = userIds.Split(',').Select(Guid.Parse).ToList();
                query = query.Where(r => idList.Contains(r.UserId));
            }

            if (startDate.HasValue)
                query = query.Where(r => r.Timestamp.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(r => r.Timestamp.Date <= endDate.Value.Date);

            if (!string.IsNullOrEmpty(workMode) && workMode != "All")
                query = query.Where(r => r.WorkMode == workMode);

            var records = query.OrderByDescending(r => r.Timestamp).ToList();

            if (dayOfWeek.HasValue)
            {
                var targetDay = (DayOfWeek)dayOfWeek.Value;
                records = records.Where(r => r.Timestamp.DayOfWeek == targetDay).ToList();
            }

            if (outsideHours.HasValue && outsideHours.Value)
            {
                records = records.Where(r =>
                    (r.CheckInTime.HasValue && (r.CheckInTime.Value.AddHours(2).TimeOfDay < new TimeSpan(9, 0, 0))) ||
                    (r.CheckOutTime.HasValue && (r.CheckOutTime.Value.AddHours(2).TimeOfDay > new TimeSpan(17, 0, 0)))
                ).ToList();
            }

            var builder = new StringBuilder();
            builder.AppendLine("EmployeeName,Date,CheckIn,CheckOut,WorkMode,TotalHours,Status");

            foreach (var r in records)
            {
                var dateStr = (r.CheckInTime ?? r.Timestamp).Date.ToString("yyyy-MM-dd");
                var checkInStr = r.CheckInTime?.ToString("HH:mm:ss") ?? "--";
                var checkOutStr = r.CheckOutTime?.ToString("HH:mm:ss") ?? "--";
                var employeeName = r.EmployeeName?.Replace(",", " ") ?? "Unknown";
                var wm = r.WorkMode ?? "N/A";
                var totalHours = r.TotalWorkingHours?.ToString("F2") ?? "--";
                var status = r.IsSuccessful ? "OK" : "Out of Range";

                builder.AppendLine($"{employeeName},{dateStr},{checkInStr},{checkOutStr},{wm},{totalHours},{status}");
            }

            var csvBytes = Encoding.UTF8.GetBytes(builder.ToString());
            return File(csvBytes, "text/csv", "AttendanceExport.csv");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error exporting data.", details = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("ForceClockIn/{targetUserId}")]
    public IActionResult ForceClockIn(Guid targetUserId)
    {
        try
        {
            var targetUser = dbContext.Users.FirstOrDefault(u => u.Id == targetUserId);
            if (targetUser == null)
                return NotFound(new { message = "User not found." });

            var today = DateTime.UtcNow.Date;
            var existingRecord = dbContext.AttendanceRecords.FirstOrDefault(r => r.UserId == targetUserId && r.CheckInTime != null && r.CheckInTime.Value.Date == today);
            if (existingRecord != null)
                return BadRequest(new { message = "User already checked in today." });

            var record = new AttendanceRecord
            {
                Id = Guid.NewGuid(),
                UserId = targetUserId,
                EmployeeName = targetUser.FullName,
                Timestamp = DateTime.UtcNow,
                CheckInTime = DateTime.UtcNow,
                IsSuccessful = true,
                WorkMode = "Office",
                Comments = "Clocked in by Admin"
            };

            dbContext.AttendanceRecords.Add(record);
            dbContext.SaveChanges();

            return Ok(new { message = "User force clocked in successfully.", record });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An internal error occurred.", details = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("ForceCheckOut/{targetUserId}")]
    public IActionResult ForceCheckOut(Guid targetUserId)
    {
        try
        {
            var record = dbContext.AttendanceRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault(r => r.UserId == targetUserId && r.CheckInTime != null && r.CheckOutTime == null);
            if (record == null)
                return BadRequest(new { message = "No active shift found." });

            if (record.CurrentBreakStartTime != null)
            {
                record.TotalBreakHours += (DateTime.UtcNow - record.CurrentBreakStartTime.Value).TotalHours;
                record.CurrentBreakStartTime = null;
            }

            record.CheckOutTime = DateTime.UtcNow;

            var workSpan = record.CheckOutTime.Value - record.CheckInTime.Value;
            record.TotalWorkingHours = workSpan.TotalHours - record.TotalBreakHours;

            dbContext.SaveChanges();

            return Ok(new { message = "User force checked out successfully.", totalWorkingHours = Math.Round(record.TotalWorkingHours.Value, 2) });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An internal error occurred.", details = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("ForceReopenShift/{targetUserId}")]
    public IActionResult ForceReopenShift(Guid targetUserId)
    {
        try
        {
            var record = dbContext.AttendanceRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault(r => r.UserId == targetUserId && r.CheckInTime != null);
            if (record == null)
                return BadRequest(new { message = "No recent shift found." });

            record.CheckOutTime = null;
            record.TotalWorkingHours = null;
            dbContext.SaveChanges();

            return Ok(new { message = "Shift re-opened successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An internal error occurred.", details = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("ForceStartBreak/{targetUserId}")]
    public IActionResult ForceStartBreak(Guid targetUserId)
    {
        try
        {
            var record = dbContext.AttendanceRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault(r => r.UserId == targetUserId && r.CheckInTime != null && r.CheckOutTime == null);
            if (record == null)
                return BadRequest(new { message = "No active shift found." });

            if (record.CurrentBreakStartTime != null)
                return BadRequest(new { message = "Break is already active." });

            record.CurrentBreakStartTime = DateTime.UtcNow;
            dbContext.SaveChanges();

            return Ok(new { message = "Break started successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An internal error occurred.", details = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("ForceEndBreak/{targetUserId}")]
    public IActionResult ForceEndBreak(Guid targetUserId)
    {
        try
        {
            var record = dbContext.AttendanceRecords.OrderByDescending(r => r.Timestamp).FirstOrDefault(r => r.UserId == targetUserId && r.CheckInTime != null && r.CheckOutTime == null);
            if (record == null)
                return BadRequest(new { message = "No active shift found." });

            if (record.CurrentBreakStartTime == null)
                return BadRequest(new { message = "No active break to end." });

            record.TotalBreakHours += (DateTime.UtcNow - record.CurrentBreakStartTime.Value).TotalHours;
            record.CurrentBreakStartTime = null;
            dbContext.SaveChanges();

            return Ok(new { message = "Break ended successfully." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An internal error occurred.", details = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("AllUsers")]
    public IActionResult AllUsers()
    {
        var users = dbContext.Users
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Username,
                u.Role,
                u.IsSuperAdmin,
                DisplayRole = u.IsSuperAdmin ? "SuperAdmin" : u.Role,
                u.SpecificPermissions
            })
            .ToList();

        return Ok(users);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("UpdateUserDetails/{userId}")]
    public IActionResult UpdateUserDetails(Guid userId, [FromBody] UpdateUserDetailsRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Username))
            return BadRequest(new { message = "Full Name and Username/Email are required." });

        var user = dbContext.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
            return NotFound(new { message = "User not found." });

        if (user.IsSuperAdmin)
        {
            var requestingUserIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var requestingUser = dbContext.Users.FirstOrDefault(u => u.Id.ToString() == requestingUserIdStr);
            if (requestingUser == null || !requestingUser.IsSuperAdmin)
                return Forbid("Only a SuperAdmin can modify a SuperAdmin.");
        }

        // Check for duplicate username
        var existingUserWithUsername = dbContext.Users.FirstOrDefault(u => u.Username.ToLower() == request.Username.ToLower() && u.Id != userId);
        if (existingUserWithUsername != null)
            return Conflict(new { message = "Another user with this username/email already exists." });

        user.FullName = request.FullName;
        user.Username = request.Username;
        dbContext.SaveChanges();

        return Ok(new { message = "User details updated successfully.", FullName = user.FullName, Username = user.Username });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("AddUser")]
    public IActionResult AddUser([FromBody] AddUserRequest request, [FromServices] AttendanceManagementSystem.Services.EmailService emailService)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Role))
            return BadRequest(new { message = "FullName, Email, and Role are required." });

        var validRoles = new[] { "Admin", "Employee" };
        if (!validRoles.Contains(request.Role))
            return BadRequest(new { message = "Invalid role specified." });

        if (dbContext.Users.Any(u => u.Username.ToLower() == request.Email.ToLower()))
            return Conflict(new { message = "User with this email already exists." });

        var password = GenerateSecurePassword(8);
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Username = request.Email,
            PasswordHash = password,
            Role = request.Role,
            IsSuperAdmin = false
        };

        dbContext.Users.Add(user);
        dbContext.SaveChanges();

        string systemUrl = "https://finovate-attendance.runasp.net/"; // Update with actual URL
        string body = $@"
            <p>Welcome to the Attendance System, {user.FullName}!</p>
            <p>Your account has been created. Please log in using the details below:</p>
            <p><b>System URL:</b> <a href='{systemUrl}'>{systemUrl}</a></p>
            <p><b>Email:</b> {user.Username}</p>
            <p><b>Password:</b> {password}</p>
            <p><i>Please change your password immediately upon your first login.</i></p>";

        emailService.SendEmail(user.Username, "Welcome to Attendance System", body);

        return Ok(new { message = "User added and email sent successfully.", userId = user.Id });
    }

    private string GenerateSecurePassword(int length)
    {
        const string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*?";
        var random = new Random();
        var chars = new char[length];
        for (int i = 0; i < length; i++)
        {
            chars[i] = validChars[random.Next(validChars.Length)];
        }
        return new string(chars);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("EditAttendanceRecord/{recordId}")]
    public IActionResult EditAttendanceRecord(Guid recordId, [FromBody] EditAttendanceRecordRequest request)
    {
        var record = dbContext.AttendanceRecords.FirstOrDefault(r => r.Id == recordId);
        if (record == null)
            return NotFound(new { message = "Attendance record not found." });

        if (request.CheckInTime.HasValue || request.CheckOutTime.HasValue)
        {
            var newCheckIn = request.CheckInTime ?? record.CheckInTime;
            var newCheckOut = request.CheckOutTime ?? record.CheckOutTime ?? DateTime.UtcNow;

            if (newCheckIn == null)
                return BadRequest(new { message = "CheckInTime cannot be null." });

            if (newCheckOut < newCheckIn)
                return BadRequest(new { message = "CheckOutTime cannot be earlier than CheckInTime." });

            var tasks = dbContext.TodoTasks.Where(t => t.AttendanceRecordId == recordId).ToList();
            if (tasks.Any())
            {
                foreach (var task in tasks)
                {
                    if (task.ActualStartTime.HasValue && task.ActualEndTime.HasValue)
                    {
                        DateTime taskStart = newCheckIn.Value.Date + task.ActualStartTime.Value;
                        if (taskStart < newCheckIn.Value) taskStart = taskStart.AddDays(1);

                        DateTime taskEnd = newCheckIn.Value.Date + task.ActualEndTime.Value;
                        if (taskEnd < taskStart) taskEnd = taskEnd.AddDays(1);

                        if (taskStart < newCheckIn.Value || taskEnd > newCheckOut)
                        {
                            return BadRequest(new { message = "Cannot modify shift times because associated TodoTasks fall outside the new bounds. Please adjust the tasks first." });
                        }
                    }
                }
            }

            record.CheckInTime = request.CheckInTime ?? record.CheckInTime;
            record.CheckOutTime = request.CheckOutTime ?? record.CheckOutTime;

            if (record.CheckOutTime.HasValue && record.CheckInTime.HasValue)
            {
                var workSpan = record.CheckOutTime.Value - record.CheckInTime.Value;
                record.TotalWorkingHours = workSpan.TotalHours - record.TotalBreakHours;
            }
        }

        if (!string.IsNullOrWhiteSpace(request.WorkMode))
        {
            record.WorkMode = request.WorkMode;
        }

        dbContext.SaveChanges();
        return Ok(new { message = "Attendance record updated successfully.", record });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteAttendanceRecord/{recordId}")]
    public IActionResult DeleteAttendanceRecord(Guid recordId)
    {
        var record = dbContext.AttendanceRecords.FirstOrDefault(r => r.Id == recordId);
        if (record == null)
            return NotFound(new { message = "Attendance record not found." });

        var tasks = dbContext.TodoTasks.Where(t => t.AttendanceRecordId == recordId).ToList();
        foreach (var task in tasks)
        {
            task.AttendanceRecordId = null;
            task.ActualStartTime = null;
            task.ActualEndTime = null;
            task.Duration = null;
            task.Status = "Pending";
        }

        dbContext.AttendanceRecords.Remove(record);
        dbContext.SaveChanges();

        return Ok(new { message = "Attendance record deleted. Associated tasks were reset to Pending." });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("EditTaskForce/{taskId}")]
    public IActionResult EditTaskForce(Guid taskId, [FromBody] EditTaskForceRequest request)
    {
        var task = dbContext.TodoTasks.FirstOrDefault(t => t.Id == taskId);
        if (task == null) return NotFound(new { message = "Task not found." });

        if (!string.IsNullOrWhiteSpace(request.TaskDescription)) task.TaskDescription = request.TaskDescription;
        if (request.TaskDetails != null) task.TaskDetails = request.TaskDetails;

        if (request.Status != null) task.Status = request.Status;

        if (request.Status == "Completed" && task.AttendanceRecordId.HasValue)
        {
            var record = dbContext.AttendanceRecords.FirstOrDefault(r => r.Id == task.AttendanceRecordId.Value);
            if (record != null)
            {
                if (request.ActualStartTime.HasValue) task.ActualStartTime = request.ActualStartTime;
                if (request.ActualEndTime.HasValue) task.ActualEndTime = request.ActualEndTime;

                if (task.ActualStartTime.HasValue && task.ActualEndTime.HasValue)
                {
                    DateTime taskStart = record.CheckInTime!.Value.Date + task.ActualStartTime.Value;
                    if (taskStart < record.CheckInTime.Value) taskStart = taskStart.AddDays(1);

                    DateTime taskEnd = record.CheckInTime.Value.Date + task.ActualEndTime.Value;
                    if (taskEnd < taskStart) taskEnd = taskEnd.AddDays(1);

                    DateTime effectiveCheckOut = record.CheckOutTime ?? DateTime.UtcNow;

                    if (taskStart < record.CheckInTime.Value || taskEnd > effectiveCheckOut)
                        return BadRequest(new { message = "Task times must fall strictly within the CheckIn and CheckOut times of the selected attendance record." });

                    task.Duration = task.ActualEndTime.Value - task.ActualStartTime.Value;
                    if (task.Duration < TimeSpan.Zero) task.Duration = task.Duration.Value.Add(TimeSpan.FromHours(24));
                }
            }
        }

        dbContext.SaveChanges();
        return Ok(new { message = "Task updated.", task });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteTaskForce/{taskId}")]
    public IActionResult DeleteTaskForce(Guid taskId)
    {
        var task = dbContext.TodoTasks.FirstOrDefault(t => t.Id == taskId);
        if (task == null) return NotFound(new { message = "Task not found." });

        dbContext.TodoTasks.Remove(task);
        dbContext.SaveChanges();
        return Ok(new { message = "Task deleted." });
    }
}

public class EditAttendanceRecordRequest
{
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public string? WorkMode { get; set; }
}

public class EditTaskForceRequest
{
    public string? TaskDescription { get; set; }
    public string? TaskDetails { get; set; }
    public string? Status { get; set; }
    public TimeSpan? ActualStartTime { get; set; }
    public TimeSpan? ActualEndTime { get; set; }
}

public class UpdateUserDetailsRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
}

public class AddUserRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}