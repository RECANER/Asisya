using Asisya.ProviderOptimizer.Domain.ValueObjects;

namespace Asisya.ProviderOptimizer.Domain.Entities;

public class Provider
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string ServiceType { get; private set; } = string.Empty; // TowTruck, Locksmith, BatteryAux
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public bool IsAvailable { get; private set; }
    public double Rating { get; private set; } // 1.0 to 5.0
    public uint RowVersion { get; private set; } // PostgreSQL xmin concurrency token
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastAssignedAt { get; private set; }

    // Parameterless constructor for EF Core
    private Provider() { }

    public Provider(Guid id, string name, string phone, string serviceType, double latitude, double longitude, double rating)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Name = !string.IsNullOrWhiteSpace(name) ? name : throw new ArgumentException("Name cannot be empty.", nameof(name));
        Phone = phone ?? string.Empty;
        ServiceType = serviceType ?? "General";
        SetLocation(latitude, longitude);
        Rating = rating >= 1.0 && rating <= 5.0 ? rating : 5.0;
        IsAvailable = true;
        CreatedAt = DateTime.UtcNow;
    }

    public GeoLocation Location => new(Latitude, Longitude);

    public void SetLocation(double latitude, double longitude)
    {
        var geo = new GeoLocation(latitude, longitude);
        Latitude = geo.Latitude;
        Longitude = geo.Longitude;
    }

    public void UpdateDetails(string name, string phone, string serviceType, GeoLocation location, double rating)
    {
        Name = !string.IsNullOrWhiteSpace(name) ? name : Name;
        Phone = phone ?? Phone;
        ServiceType = !string.IsNullOrWhiteSpace(serviceType) ? serviceType : ServiceType;
        SetLocation(location.Latitude, location.Longitude);
        UpdateRating(rating);
    }

    public void MakeAvailable()
    {
        IsAvailable = true;
    }

    public void AssignService()
    {
        IsAvailable = false;
    }

    public void ReserveForService()
    {
        if (!IsAvailable)
            throw new InvalidOperationException($"Provider {Name} ({Id}) is not currently available for reservation.");

        IsAvailable = false;
        LastAssignedAt = DateTime.UtcNow;
    }

    public void ReleaseService()
    {
        IsAvailable = true;
    }

    public void UpdateRating(double newRating)
    {
        if (newRating >= 1.0 && newRating <= 5.0)
        {
            Rating = Math.Round(newRating, 1);
        }
    }
}
