using AIUMAP.Domain.Enums;
             
namespace AIUMAP.Domain.Entities;

public class Location
{
    public Guid Id { get; private set; }

    /// <summary>
    /// Name and Code are nullable property/strings, EFCore's private constructor creates the object before it fills the value, so the compiler will warn that they are null. =default! saays trust me it will be set
    /// </summary>
    public string Name { get; private set; } = default!;
    public string Code { get; private set; } = default!;
    public LocationType Type { get; private set; }
    public string? Description { get; private set; }
    public string? FloorHint { get; private set; }

    /// <summary>
    /// Marker position. Longitude comes first (east-west), then latitude (north-south).
    /// </summary>
    public double Longitude { get; private set; }
    public double Latitude { get; private set; }

    public double? EntranceLongitude { get; private set; }
    public double? EntranceLatitude { get; private set; }

    public Guid? ParentId { get; private set; }
    public Location? Parent { get; private set; }
    public ICollection<Location> Children { get; private set; } = [];

    public bool IsActive { get; private set; } = true;

    // Used by EF Core when it loads a row from the database.
    private Location() { }

    public Location(string name, string code, LocationType type, double longitude, double latitude)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ValidateCoordinates(longitude, latitude);

        Id = Guid.CreateVersion7();
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        Type = type;
        Longitude = longitude;
        Latitude = latitude;
    }

    public void SetEntrance(double longitude, double latitude)
    {
        ValidateCoordinates(longitude, latitude);
        EntranceLongitude = longitude;
        EntranceLatitude = latitude;
    }

    public void SetDetails(string? description, string? floorHint)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        FloorHint = string.IsNullOrWhiteSpace(floorHint) ? null : floorHint.Trim();
    }

    public void SetParent(Guid parentId)
    {
        if (parentId == Id)
            throw new ArgumentException("A location cannot be its own parent.", nameof(parentId));

        ParentId = parentId;
    }

    public void SetActive(bool isActive) => IsActive = isActive;

    private static void ValidateCoordinates(double longitude, double latitude)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(longitude, -180);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(longitude, 180);
        ArgumentOutOfRangeException.ThrowIfLessThan(latitude, -90);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(latitude, 90);
    }
}