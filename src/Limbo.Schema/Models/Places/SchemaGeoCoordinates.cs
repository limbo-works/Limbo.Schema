using Newtonsoft.Json;

namespace Limbo.Schema.Models.Places;

/// <summary>
/// The geographic coordinates of a place or event.
/// </summary>
/// <see href="https://schema.org/GeoCoordinates"/>
public class SchemaGeoCoordinates : SchemaThing {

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

    public SchemaGeoCoordinates() : base(Type) { }

    public SchemaGeoCoordinates(double latitude, double longitude) : base(Type) {
        Latitude = latitude;
        Longitude = longitude;
    }

    #endregion

    #region Static methods

    public static SchemaGeoCoordinates Create(double latitude, double longitude) {
        return new SchemaGeoCoordinates(latitude, longitude);
    }

    #endregion

}
