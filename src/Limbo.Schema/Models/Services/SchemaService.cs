using Limbo.Schema.Models.Offers;
using Limbo.Schema.Models.Organizations;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Services;

/// <summary>
/// A service provided by an organization, e.g. legal advice.
/// </summary>
/// <see href="https://schema.org/Service"/>
public class SchemaService : SchemaThing {

    public new const string Type = "Service";

    /// <summary>
    /// The organization providing the service, or a reference to it.
    /// </summary>
    /// <see href="https://schema.org/provider"/>
    [JsonProperty("provider", NullValueHandling = NullValueHandling.Ignore)]
    public IOrganization? Provider { get; set; }

    /// <summary>
    /// The type of service being offered, e.g. <c>Corporate legal advice</c>.
    /// </summary>
    /// <see href="https://schema.org/serviceType"/>
    [JsonProperty("serviceType", NullValueHandling = NullValueHandling.Ignore)]
    public string? ServiceType { get; set; }

    /// <summary>
    /// The geographic area where the service is provided.
    /// </summary>
    /// <see href="https://schema.org/areaServed"/>
    [JsonProperty("areaServed", NullValueHandling = NullValueHandling.Ignore)]
    public IAreaServed? AreaServed { get; set; }

    /// <summary>
    /// A catalog of the offers (e.g. sub-services) that make up this service.
    /// </summary>
    /// <see href="https://schema.org/hasOfferCatalog"/>
    [JsonProperty("hasOfferCatalog", NullValueHandling = NullValueHandling.Ignore)]
    public SchemaOfferCatalog? HasOfferCatalog { get; set; }

    public SchemaService() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaService(string type) : base(type) { }

    public static SchemaService Create() => new();

}
