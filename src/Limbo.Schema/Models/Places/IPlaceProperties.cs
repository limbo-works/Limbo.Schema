using Limbo.Schema.Models.Addresses;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Places;

/// <summary>
/// Interface describing the common properties of a place, such as <c>address</c> and <c>containsPlace</c>.
/// </summary>
/// <see href="https://schema.org/Place"/>
public interface IPlaceProperties : IPlace {

    [JsonProperty("address")]
    SchemaAddressList Addresses { get; }

    [JsonProperty("containsPlace")]
    SchemaPlaceList ContainsPlaces { get; }

    /// <see href="https://schema.org/geo"/>
    [JsonProperty("geo", NullValueHandling = NullValueHandling.Ignore)]
    SchemaGeoCoordinates? Geo { get; set; }

}