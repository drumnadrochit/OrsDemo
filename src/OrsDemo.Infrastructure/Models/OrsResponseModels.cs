using System.Text.Json;
using System.Text.Json.Serialization;

namespace OrsDemo.Infrastructure.Models;

// Handles GeoJSON feature IDs and similar fields that ORS may return as either
// a JSON string or a JSON number.
internal sealed class FlexibleStringConverter : JsonConverter<string?>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => reader.GetInt64().ToString(),
            JsonTokenType.Null => null,
            _ => throw new JsonException($"Unexpected token {reader.TokenType} when reading string.")
        };

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else writer.WriteStringValue(value);
    }
}

// Handles double? fields where ORS may return "Infinity"/"-Infinity"/"NaN" as
// quoted strings (e.g. unreachable matrix cells) or plain JSON numbers.
internal sealed class FlexibleDoubleConverter : JsonConverter<double?>
{
    public override double? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;
        if (reader.TokenType == JsonTokenType.Number) return reader.GetDouble();
        if (reader.TokenType == JsonTokenType.String)
        {
            var s = reader.GetString();
            if (s is null) return null;
            if (s.Equals("Infinity", StringComparison.OrdinalIgnoreCase)) return double.PositiveInfinity;
            if (s.Equals("-Infinity", StringComparison.OrdinalIgnoreCase)) return double.NegativeInfinity;
            if (s.Equals("NaN", StringComparison.OrdinalIgnoreCase)) return double.NaN;
            if (double.TryParse(s, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out var d)) return d;
            throw new JsonException($"Cannot convert \"{s}\" to Double.");
        }
        throw new JsonException($"Unexpected token {reader.TokenType} when reading Double.");
    }

    public override void Write(Utf8JsonWriter writer, double? value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else writer.WriteNumberValue(value.Value);
    }
}

// ── GeoJSON primitives ────────────────────────────────────────────────────

public class GeoJsonGeometry
{
    public string Type { get; set; } = string.Empty;
    public JsonElement Coordinates { get; set; }
}

public class GeoJsonFeature<TProps>
{
    public string Type { get; set; } = "Feature";
    public string? Id { get; set; }
    public GeoJsonGeometry? Geometry { get; set; }
    public TProps? Properties { get; set; }
}

public class GeoJsonFeatureCollection<TProps>
{
    public string Type { get; set; } = "FeatureCollection";
    public List<GeoJsonFeature<TProps>>? Features { get; set; }
    public double[]? Bbox { get; set; }
}

// ── Directions ────────────────────────────────────────────────────────────

public class OrsDirectionsResponse
{
    public string Type { get; set; } = string.Empty;
    public List<OrsRouteFeature>? Features { get; set; }
    public double[]? Bbox { get; set; }
}

public class OrsRouteFeature
{
    public double[]? Bbox { get; set; }
    public GeoJsonGeometry? Geometry { get; set; }
    public OrsRouteProperties? Properties { get; set; }
}

public class OrsRouteProperties
{
    public OrsRouteSummary? Summary { get; set; }
    public List<OrsSegment>? Segments { get; set; }
    public int[]? WayPoints { get; set; }
}

public class OrsRouteSummary
{
    public double Distance { get; set; }
    public double Duration { get; set; }
    public double? Ascent { get; set; }
    public double? Descent { get; set; }
}

public class OrsSegment
{
    public double Distance { get; set; }
    public double Duration { get; set; }
    public List<OrsStep>? Steps { get; set; }
}

public class OrsStep
{
    public double Distance { get; set; }
    public double Duration { get; set; }
    public int Type { get; set; }
    public string Instruction { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int[]? WayPoints { get; set; }
}

// ── Isochrones ────────────────────────────────────────────────────────────

public class OrsIsochroneProperties
{
    public double? Area { get; set; }
    public double? ReachFactor { get; set; }
    public double? TotalPop { get; set; }
    public double? Value { get; set; }
    public string? RangeType { get; set; }
}

// ── Matrix ────────────────────────────────────────────────────────────────

public class OrsMatrixResponse
{
    public List<List<double?>>? Durations { get; set; }
    public List<List<double?>>? Distances { get; set; }
    public List<OrsMatrixWaypoint>? Destinations { get; set; }
    public List<OrsMatrixWaypoint>? Sources { get; set; }
}

public class OrsMatrixWaypoint
{
    public double[]? Location { get; set; }
    public string? Name { get; set; }
}

// ── POIs ──────────────────────────────────────────────────────────────────

public class OrsPoiProperties
{
    public long? OsmId { get; set; }
    public string? OsmType { get; set; }
    public OrsPoiCategory? Category { get; set; }
    public OrsPoiAddress? Address { get; set; }
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? OpeningHours { get; set; }
}

public class OrsPoiCategory
{
    public long? CategoryId { get; set; }
    public string? CategoryName { get; set; }
}

public class OrsPoiAddress
{
    public string? Street { get; set; }
    public string? HouseNumber { get; set; }
    public string? City { get; set; }
    public string? PostCode { get; set; }
    public string? Country { get; set; }
}

// ── Elevation ─────────────────────────────────────────────────────────────

public class OrsElevationPointResponse
{
    public GeoJsonGeometry? Geometry { get; set; }
    public string? Type { get; set; }
}

public class OrsElevationLineResponse
{
    public GeoJsonGeometry? Geometry { get; set; }
    public string? Type { get; set; }
}

// ── Geocoding ─────────────────────────────────────────────────────────────

public class OrsGeocodingProperties
{
    public string? Id { get; set; }
    public string? Layer { get; set; }
    public string? Source { get; set; }
    public string? SourceId { get; set; }
    public string? Name { get; set; }
    public string? HouseNumber { get; set; }
    public string? Street { get; set; }
    public string? Locality { get; set; }
    public string? Borough { get; set; }
    public string? City { get; set; }
    public string? County { get; set; }
    public string? Region { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? CountryA { get; set; }
    public string? Label { get; set; }
    public double? Confidence { get; set; }
    public string? MatchType { get; set; }
    public double? Distance { get; set; }
    public string? Accuracy { get; set; }
}

// ── Optimization ─────────────────────────────────────────────────────────

public class OrsOptimizationResponse
{
    public OrsOptimizationSummary? Summary { get; set; }
    public List<OrsOptimizedRoute>? Routes { get; set; }
    public List<OrsUnassigned>? Unassigned { get; set; }
}

public class OrsOptimizationSummary
{
    public long Cost { get; set; }
    public long Duration { get; set; }
    public long Distance { get; set; }
}

public class OrsOptimizedRoute
{
    public int Vehicle { get; set; }
    public long Cost { get; set; }
    public long Duration { get; set; }
    public long Distance { get; set; }
    public long WaitingTime { get; set; }
    public long ServiceTime { get; set; }
    public List<OrsOptimizationStep>? Steps { get; set; }
    public List<int>? Delivery { get; set; }
    public List<int>? Pickup { get; set; }
}

public class OrsOptimizationStep
{
    public string? Type { get; set; }
    public long? Job { get; set; }
    public long? Shipment { get; set; }
    public long Arrival { get; set; }
    public long Duration { get; set; }
    public List<long>? Load { get; set; }
    public double[]? Location { get; set; }
}

public class OrsUnassigned
{
    public long Id { get; set; }
    public string? Type { get; set; }
}

// ── Snapping ──────────────────────────────────────────────────────────────

public class OrsSnapResponse
{
    public List<OrsSnapFeature?>? Features { get; set; }
    public string? Type { get; set; }
}

public class OrsSnapFeature
{
    public GeoJsonGeometry? Geometry { get; set; }
    public OrsSnapProperties? Properties { get; set; }
}

public class OrsSnapProperties
{
    public int? SourceId { get; set; }
    public double? Distance { get; set; }
    public string? Name { get; set; }
}

// ── Export ────────────────────────────────────────────────────────────────

public class OrsExportResponse
{
    public List<OrsExportNode>? Nodes { get; set; }
    public List<OrsExportEdge>? Edges { get; set; }
}

public class OrsExportNode
{
    public int NodeId { get; set; }
    public double[]? Location { get; set; }
}

public class OrsExportEdge
{
    public int FromId { get; set; }
    public int ToId { get; set; }
    public double Weight { get; set; }
    public bool Bothways { get; set; }
}
