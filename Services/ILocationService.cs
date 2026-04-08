namespace AttendanceManagementSystem.Services;

public interface ILocationService
{
    double CalculateDistance(double userLat, double userLng, double officeLat, double officeLng);
}
