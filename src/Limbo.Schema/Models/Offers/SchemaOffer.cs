using Newtonsoft.Json;

namespace Limbo.Schema.Models.Offers;

/// <summary>
/// An offer to provide a service or a product, e.g. the ticket price of an event or a service in an offer catalog.
/// </summary>
/// <see href="https://schema.org/Offer"/>
public class SchemaOffer : SchemaThing, IItemListElement {

    public new const string Type = "Offer";

    /// <summary>
    /// The price, as text so that the value is written exactly as given (e.g. <c>"0"</c> or <c>"149.95"</c>).
    /// </summary>
    /// <see href="https://schema.org/price"/>
    [JsonProperty("price", NullValueHandling = NullValueHandling.Ignore)]
    public string? Price { get; set; }

    /// <summary>
    /// The currency of the price, in ISO 4217 format (e.g. <c>DKK</c>).
    /// </summary>
    /// <see href="https://schema.org/priceCurrency"/>
    [JsonProperty("priceCurrency", NullValueHandling = NullValueHandling.Ignore)]
    public string? PriceCurrency { get; set; }

    /// <summary>
    /// The availability, e.g. <c>https://schema.org/InStock</c>.
    /// </summary>
    /// <see href="https://schema.org/availability"/>
    [JsonProperty("availability", NullValueHandling = NullValueHandling.Ignore)]
    public string? Availability { get; set; }

    /// <summary>
    /// When the offer becomes valid, e.g. when tickets go on sale.
    /// </summary>
    /// <see href="https://schema.org/validFrom"/>
    [JsonProperty("validFrom", NullValueHandling = NullValueHandling.Ignore)]
    public IDate? ValidFrom { get; set; }

    /// <summary>
    /// When the offer stops being valid, e.g. the signup deadline of an event.
    /// </summary>
    /// <see href="https://schema.org/validThrough"/>
    [JsonProperty("validThrough", NullValueHandling = NullValueHandling.Ignore)]
    public IDate? ValidThrough { get; set; }

    /// <summary>
    /// The item being offered, e.g. a <see cref="Services.SchemaService"/>.
    /// </summary>
    /// <see href="https://schema.org/itemOffered"/>
    [JsonProperty("itemOffered", NullValueHandling = NullValueHandling.Ignore)]
    public IThing? ItemOffered { get; set; }

    public SchemaOffer() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaOffer(string type) : base(type) { }

    public static SchemaOffer Create() => new();

}
