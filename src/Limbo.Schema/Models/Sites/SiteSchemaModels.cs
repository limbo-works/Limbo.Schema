using System.Collections.Generic;
using Limbo.Schema.Models.Media;
using Limbo.Schema.Models.Organizations;
using Limbo.Schema.Models.Places;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Sites;

// Extensions for the v1.0.0-alpha002 model surface. Existing string Logo callers
// continue to use SchemaOrganization. This model serializes a structured logo.
public class SiteOrganization : SchemaOrganization {
    public SiteOrganization(string type = "Organization") : base(type) { }

    [JsonProperty("logo", NullValueHandling = NullValueHandling.Ignore)]
    public new SchemaImageObject? Logo { get; set; }

    [JsonProperty("taxID", NullValueHandling = NullValueHandling.Ignore)]
    public string? TaxId { get; set; }

    [JsonProperty("telephone", NullValueHandling = NullValueHandling.Ignore)]
    public string? Telephone { get; set; }

    [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
    public string? Email { get; set; }

    [JsonProperty("location")]
    public SchemaPlaceList Locations { get; } = new();

    public bool ShouldSerializeLocations() => Locations.Count > 0;
}

public class SitePage : SchemaCreativeWork {
    public SitePage(string type = "WebPage") : base(type) { }

    [JsonProperty("mainEntity", NullValueHandling = NullValueHandling.Ignore)]
    public SchemaReference? MainEntity { get; set; }

    [JsonProperty("breadcrumb", NullValueHandling = NullValueHandling.Ignore)]
    public SchemaReference? Breadcrumb { get; set; }
}

public class SiteBreadcrumbList : SchemaThing {
    public SiteBreadcrumbList() : base("BreadcrumbList") { }

    [JsonProperty("itemListElement")]
    public List<SiteBreadcrumbItem> Items { get; } = new();
}

public sealed record SiteBreadcrumbItem(
    [property: JsonProperty("position")] int Position,
    [property: JsonProperty("name")] string Name,
    [property: JsonProperty("item")] string Item
) {
    [JsonProperty("@type")]
    public string Type => "ListItem";
}

public sealed class SearchEntryPoint : SchemaEntryPoint, ITarget {
    [JsonProperty("urlTemplate")]
    public required string UrlTemplate { get; init; }
}
