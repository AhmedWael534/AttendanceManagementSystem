using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AttendanceManagementSystem.Data;
using AttendanceManagementSystem.Models;

namespace AttendanceManagementSystem.Services;

public class MidnightCheckoutService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MidnightCheckoutService> _logger;

    public MidnightCheckoutService(IServiceProvider serviceProvider, ILogger<MidnightCheckoutService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MidnightCheckoutService is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var egyptZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                var egyptTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptZone);

                // Run only between 00:00 and 00:01 AM
                if (egyptTime.Hour == 0 && egyptTime.Minute == 0)
                {
                    _logger.LogInformation("Midnight reached in Egypt Standard Time. Checking for open shifts...");
                    
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        
                        var openShifts = dbContext.AttendanceRecords
                            .Where(r => r.CheckInTime != null && r.CheckOutTime == null)
                            .ToList();

                        if (openShifts.Any())
                        {
                            foreach (var record in openShifts)
                            {
                                // End of the day for the shift
                                var shiftDate = record.CheckInTime!.Value.Date;
                                var endOfDayUtc = shiftDate.AddHours(23).AddMinutes(59).AddSeconds(59);
                                
                                record.CheckOutTime = endOfDayUtc;
                                
                                if (record.CurrentBreakStartTime != null)
                                {
                                    record.TotalBreakHours += (endOfDayUtc - record.CurrentBreakStartTime.Value).TotalHours;
                                    record.CurrentBreakStartTime = null;
                                }

                                var workSpan = record.CheckOutTime.Value - record.CheckInTime.Value;
                                record.TotalWorkingHours = workSpan.TotalHours - record.TotalBreakHours;
                            }

                            await dbContext.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"{openShifts.Count} shifts were automatically checked out.");
                        }
                        else
                        {
                             _logger.LogInformation("No open shifts found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred executing MidnightCheckoutService.");
            }

            // Wait 1 minute before running again
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }

        _logger.LogInformation("MidnightCheckoutService is stopping.");
    }
}