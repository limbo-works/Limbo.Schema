using System.Collections.Generic;
using Limbo.Schema.Models.Organizations;
using Limbo.Schema.Models.Places;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Sites;

/// <summary>
/// An organization with the site-specific extras <c>taxID</c> and <c>location</c>. Logo, telephone and email are
/// inherited from <see cref="SchemaOrganization"/>.
/// </summary>
public class SiteOrganization : SchemaOrganization {
    public SiteOrganization(string type = "Organization") : base(type) { }

    [JsonProperty("taxID", NullValueHandling = NullValueHandling.Ignore)]
    public string? TaxId { get; set; }

    [JsonProperty("location")]
    public SchemaPlaceList Locations { get; } = new();

    public bool ShouldSerializeLocations() => Locations.Count > 0;
}

/// <summary>
/// A <see cref="SchemaWebPage"/> with a custom schema type. Main entity and breadcrumb are inherited.
/// </summary>
public class SitePage : SchemaWebPage {
    public SitePage(string type = "WebPage") : base(type) { }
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

/// <summary>
/// Kept for existing callers: <see cref="SchemaEntryPoint"/> now has <see cref="SchemaEntryPoint.UrlTemplate"/>.
/// </summary>
public sealed class SearchEntryPoint : SchemaEntryPoint;
