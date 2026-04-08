using System;

namespace AttendanceManagementSystem.Services;

public class LocationService : ILocationService
{
    public double CalculateDistance(double userLat, double userLng, double officeLat, double officeLng)
    {
        const double EarthRadiusMeters = 6371000;

        var dLat = DegreesToRadians(officeLat - userLat);
        var dLon = DegreesToRadians(officeLng - userLng);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(userLat)) * Math.Cos(DegreesToRadians(officeLat)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusMeters * c;
    }

    private double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}
