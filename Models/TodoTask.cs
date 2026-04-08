using System;

namespace AttendanceManagementSystem.Models;

public class TodoTask
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string TaskDescription { get; set; } = string.Empty;
    public string? TaskDetails { get; set; }
    public string? Category { get; set; }
    public string? SubCategory { get; set; }
    public string Status { get; set; } = "Pending";
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public TimeSpan? ActualStartTime { get; set; }
    public TimeSpan? ActualEndTime { get; set; }
    public TimeSpan? Duration { get; set; }
    public Guid? AttendanceRecordId { get; set; }
    public AttendanceRecord? AttendanceRecord { get; set; }
}