using System;

namespace AttendanceManagementSystem.Models;

public class AttendanceRecord
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public DateTime? CurrentBreakStartTime { get; set; }
    public double TotalBreakHours { get; set; } = 0;
    public double? TotalWorkingHours { get; set; }
    public string WorkMode { get; set; } = string.Empty;
    public string? Comments { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double DistanceToOffice { get; set; }
    public bool IsSuccessful { get; set; }
    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
