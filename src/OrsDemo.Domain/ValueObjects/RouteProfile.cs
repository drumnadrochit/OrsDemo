namespace OrsDemo.Domain.ValueObjects;

/// <summary>
/// ORS routing profile value object (Strategy identifier).
/// Pattern: Value Object + Strategy (refactoring.guru)
/// </summary>
public sealed class RouteProfile : IEquatable<RouteProfile>
{
    public string Value { get; }

    private RouteProfile(string value) => Value = value;

    // ── Supported profiles ─────────────────────────────────────────────────
    public static readonly RouteProfile DrivingCar     = new("driving-car");
    public static readonly RouteProfile DrivingHgv     = new("driving-hgv");
    public static readonly RouteProfile CyclingRegular  = new("cycling-regular");
    public static readonly RouteProfile CyclingRoad     = new("cycling-road");
    public static readonly RouteProfile CyclingMountain = new("cycling-mountain");
    public static readonly RouteProfile CyclingElectric = new("cycling-electric");
    public static readonly RouteProfile FootWalking     = new("foot-walking");
    public static readonly RouteProfile FootHiking      = new("foot-hiking");
    public static readonly RouteProfile Wheelchair      = new("wheelchair");

    private static readonly Dictionary<string, RouteProfile> _all = new(StringComparer.OrdinalIgnoreCase)
    {
        [DrivingCar.Value]     = DrivingCar,
        [DrivingHgv.Value]     = DrivingHgv,
        [CyclingRegular.Value]  = CyclingRegular,
        [CyclingRoad.Value]     = CyclingRoad,
        [CyclingMountain.Value] = CyclingMountain,
        [CyclingElectric.Value] = CyclingElectric,
        [FootWalking.Value]     = FootWalking,
        [FootHiking.Value]      = FootHiking,
        [Wheelchair.Value]      = Wheelchair,
    };

    /// <summary>Factory – throws if the profile name is not recognised.</summary>
    public static RouteProfile From(string value)
    {
        if (_all.TryGetValue(value, out var profile)) return profile;
        throw new ArgumentException($"Unknown route profile: '{value}'.", nameof(value));
    }

    public static IReadOnlyCollection<RouteProfile> All => _all.Values;

    public override string ToString() => Value;
    public bool Equals(RouteProfile? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => Equals(obj as RouteProfile);
    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);
}
