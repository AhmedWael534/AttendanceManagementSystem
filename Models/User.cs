using System;
using System.Collections.Generic;

namespace AttendanceManagementSystem.Models;

public class User
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? SpecificPermissions { get; set; }
    public bool IsSuperAdmin { get; set; }

    // Relationships
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<TodoTask> TodoTasks { get; set; } = new List<TodoTask>();
}