using Newtonsoft.Json;

namespace Limbo.Schema.Models.Places;

/// <summary>
/// The geographic coordinates of a place or event.
/// </summary>
/// <see href="https://schema.org/GeoCoordinates"/>
public class SchemaGeoCoordinates : SchemaThing {

    /// <summary>
    /// The schema.org type, <c>GeoCoordinates</c>.
    /// </summary>
    public new const string Type = "GeoCoordinates";

    #region Properties

    /// <summary>
    /// The latitude of a location, e.g. <c>55.676098</c>, in WGS 84.
    /// </summary>
    /// <see href="https://schema.org/latitude"/>
    [JsonProperty("latitude")]
    public double Latitude { get; set; }

    /// <summary>
    /// The longitude of a location, e.g. <c>12.568337</c>, in WGS 84.
    /// </summary>
    /// <see href="https://schema.org/longitude"/>
    [JsonProperty("longitude")]
    public double Longitude { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance at latitude and longitude <c>0</c>.
    /// </summary>
    public SchemaGeoCoordinates() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified coordinates.
    /// </summary>
    /// <param name="latitude">The latitude, in WGS 84.</param>
    /// <param name="longitude">The longitude, in WGS 84.</param>
    public SchemaGeoCoordinates(double latitude, double longitude) : base(Type) {
        Latitude = latitude;
        Longitude = longitude;
    }

    #endregion

    #region Static methods

    /// <summary>
    /// Returns a new instance with the specified coordinates.
    /// </summary>
    /// <param name="latitude">The latitude, in WGS 84.</param>
    /// <param name="longitude">The longitude, in WGS 84.</param>
    public static SchemaGeoCoordinates Create(double latitude, double longitude) {
        return new SchemaGeoCoordinates(latitude, longitude);
    }

    #endregion

}
