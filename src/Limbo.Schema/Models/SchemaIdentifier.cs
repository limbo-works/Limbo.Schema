using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// An identifier written as a <c>PropertyValue</c>, e.g. an ORCID, DOI or VAT number, for the <c>identifier</c>
/// property.
/// </summary>
/// <see href="https://schema.org/PropertyValue"/>
/// <see href="https://schema.org/identifier"/>
public class SchemaIdentifier {

    [JsonProperty("@type")]
    public string Type => "PropertyValue";

    [JsonProperty("propertyID")]
    public required string PropertyId { get; set; }

    [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
    public string? Name { get; set; }

    [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
    public string? Description { get; set; }

    [JsonProperty("value")]
    public required string Value { get; set; }

    [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
    public string? Url { get; set; }

}