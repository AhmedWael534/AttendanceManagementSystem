using Microsoft.EntityFrameworkCore;
using AttendanceManagementSystem.Models;

namespace AttendanceManagementSystem.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<TodoTask> TodoTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var dummyPasswordHash = "hashed_123456";

        // Employee GUIDs
        var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var managerId1 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var managerId2 = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var emp1 = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var emp2 = Guid.Parse("55555555-5555-5555-5555-555555555555");
        var emp3 = Guid.Parse("66666666-6666-6666-6666-666666666666");
        var emp4 = Guid.Parse("77777777-7777-7777-7777-777777777777");
        var emp5 = Guid.Parse("88888888-8888-8888-8888-888888888888");
        var emp6 = Guid.Parse("99999999-9999-9999-9999-999999999999");
        var emp7 = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var emp8 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        modelBuilder.Entity<User>().HasData(
            new User { Id = adminId, FullName = "Ahmed Amin", Username = "ahmed.amin@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Admin", IsSuperAdmin = true },
            new User { Id = managerId1, FullName = "Tarek Metwally", Username = "Tarek.Abdelfattah@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Admin" },
            new User { Id = managerId2, FullName = "Khaled Hamada", Username = "khaled.hamada@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Admin" },
            new User { Id = emp1, FullName = "Ahmed Wael", Username = "ahmed.wael@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" },
            new User { Id = emp2, FullName = "Mohamed Ali", Username = "mohamed.ali@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" },
            new User { Id = emp3, FullName = "Ahmed Fawzy", Username = "ahmed.fawzy@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" },
            new User { Id = emp4, FullName = "Youssef Lashin", Username = "youssef.lashin@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" },
            new User { Id = emp5, FullName = "Ahmed Elhennawy", Username = "ahmed.elhennawy@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" },
            new User { Id = emp6, FullName = "Farah Ashraf", Username = "farah.ashraf@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" },
            new User { Id = emp7, FullName = "Shimaa Mohamed", Username = "shimaa.mohamed@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" },
            new User { Id = emp8, FullName = "Nour Safan", Username = "nour.safan@ictmisr.com", PasswordHash = dummyPasswordHash, Role = "Employee" }
        );

        // Relationships
        modelBuilder.Entity<AttendanceRecord>()
            .HasOne(a => a.User)
            .WithMany(u => u.AttendanceRecords)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TodoTask>()
            .HasOne(t => t.User)
            .WithMany(u => u.TodoTasks)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<TodoTask>()
            .HasOne(t => t.AttendanceRecord)
            .WithMany(a => a.Tasks)
            .HasForeignKey(t => t.AttendanceRecordId)
            .OnDelete(DeleteBehavior.Cascade);


        // Deterministic Seed Data Generator
        var random = new Random(100);
        // End date strictly set to April 6, 2026 (Today)
        var baseDate = new DateTime(2026, 4, 6, 0, 0, 0, DateTimeKind.Utc);
        var records = new List<AttendanceRecord>();
        var tasks = new List<TodoTask>();

        var allEmployees = new[]
        {
            new { Id = emp1, Name = "Ahmed Wael", EmpIndex = 1 },
            new { Id = emp2, Name = "Mohamed Ali", EmpIndex = 2 },
            new { Id = emp3, Name = "Ahmed Fawzy", EmpIndex = 3 },
            new { Id = emp4, Name = "Youssef Lashin", EmpIndex = 4 },
            new { Id = emp5, Name = "Ahmed Elhennawy", EmpIndex = 5 },
            new { Id = emp6, Name = "Farah Ashraf", EmpIndex = 6 },
            new { Id = emp7, Name = "Shimaa Mohamed", EmpIndex = 7 },
            new { Id = emp8, Name = "Nour Safan", EmpIndex = 8 }
        };

        var frontEndTasks = new[] { "Build Dashboard UI", "Fix Responsive Issues", "Implement Dark Mode", "Optimize CSS/JS", "Create React Components" };
        var backEndTasks = new[] { "Design API Endpoints", "Database Migration", "Fix Logic Bug", "Write Unit Tests", "Integrate Third-party Service" };
        var genericTasks = new[] { "Daily Standup Meeting", "Code Review", "Client Requirements Discussion", "Documentation", "Deployment Prep" };

        // Loop from 60 days ago down to 0 (today, April 6)
        for (int i = 60; i >= 0; i--)
        {
            var loopDate = baseDate.AddDays(-i);
            // Skip weekends (Friday and Saturday in Egypt)
            if (loopDate.DayOfWeek == DayOfWeek.Friday || loopDate.DayOfWeek == DayOfWeek.Saturday) continue;

            foreach (var emp in allEmployees)
            {
                if (random.Next(100) > 10) // 90% chance of attendance
                {
                    // Generate a DETERMINISTIC Guid for the record so EF Core is happy
                    var recordIdStr = $"A0000000-0000-0000-0000-{emp.EmpIndex:D4}{i:D8}";
                    var recordId = Guid.Parse(recordIdStr);

                    var isWfh = random.Next(100) > 75; // 25% WFH

                    // Highly varied check-in (8:00 AM to 11:00 AM)
                    var checkInTime = loopDate.AddHours(8).AddMinutes(random.Next(0, 180));
                    // Varied check-out (7 to 9.5 hours later)
                    var checkOutTime = checkInTime.AddHours(7).AddMinutes(random.Next(0, 150));
                    var totalBreak = Math.Round(random.NextDouble() * 1.5, 2);

                    records.Add(new AttendanceRecord
                    {
                        Id = recordId,
                        UserId = emp.Id,
                        EmployeeName = emp.Name,
                        Timestamp = checkInTime,
                        CheckInTime = checkInTime,
                        CheckOutTime = checkOutTime,
                        TotalWorkingHours = Math.Round((checkOutTime - checkInTime).TotalHours - totalBreak, 2),
                        TotalBreakHours = totalBreak,
                        WorkMode = isWfh ? "WFH" : "Office",
                        IsSuccessful = random.Next(100) > 5,
                        DistanceToOffice = isWfh ? 0 : random.Next(10, 2400)
                    });

                    // Varied number of tasks (1 to 5 per day)
                    int numTasks = random.Next(1, 6);
                    var currentTaskStartTime = new TimeSpan(checkInTime.Hour, checkInTime.Minute, 0).Add(TimeSpan.FromMinutes(random.Next(10, 45)));

                    for (int t = 0; t < numTasks; t++)
                    {
                        var taskDuration = TimeSpan.FromMinutes(random.Next(20, 200));
                        var taskEnd = currentTaskStartTime.Add(taskDuration);

                        var checkOutTimeSpan = new TimeSpan(checkOutTime.Hour, checkOutTime.Minute, 0);
                        if (taskEnd > checkOutTimeSpan) taskEnd = checkOutTimeSpan;

                        string taskDesc = "";
                        int rType = random.Next(3);
                        if (rType == 0) taskDesc = frontEndTasks[random.Next(frontEndTasks.Length)];
                        else if (rType == 1) taskDesc = backEndTasks[random.Next(backEndTasks.Length)];
                        else taskDesc = genericTasks[random.Next(genericTasks.Length)];

                        // Generate a DETERMINISTIC Guid for the task
                        var taskIdStr = $"B0000000-0000-0000-0000-{emp.EmpIndex:D4}{i:D4}{t:D4}";
                        var taskId = Guid.Parse(taskIdStr);

                        tasks.Add(new TodoTask
                        {
                            Id = taskId,
                            UserId = emp.Id,
                            AttendanceRecordId = recordId,
                            Date = loopDate,
                            TaskDescription = taskDesc,
                            TaskDetails = "Completed as planned.",
                            Status = "Completed",
                            ActualStartTime = currentTaskStartTime,
                            ActualEndTime = taskEnd,
                            Duration = taskEnd - currentTaskStartTime
                        });

                        currentTaskStartTime = taskEnd.Add(TimeSpan.FromMinutes(random.Next(5, 60)));
                        if (currentTaskStartTime >= checkOutTimeSpan) break;
                    }
                }
            }
        }

        modelBuilder.Entity<AttendanceRecord>().HasData(records);
        modelBuilder.Entity<TodoTask>().HasData(tasks);
    }
}
