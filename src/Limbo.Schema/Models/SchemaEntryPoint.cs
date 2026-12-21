using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// An entry point, within some Web-based protocol.
/// </summary>
/// <see href="https://schema.org/EntryPoint"/>
public class SchemaEntryPoint : SchemaThing, ITarget {

    public new const string Type = "EntryPoint";

    /// <summary>
    /// An URL template (RFC 6570) for constructing a valid HTTP request, e.g. <c>https://example.com/search?q={search_term_string}</c>.
    /// </summary>
    /// <see href="https://schema.org/urlTemplate"/>
    [JsonProperty("urlTemplate", NullValueHandling = NullValueHandling.Ignore)]
    public string? UrlTemplate { get; set; }

    public SchemaEntryPoint() : base(Type) { }

    public static SchemaEntryPoint Create(string? urlTemplate = null) => new() { UrlTemplate = urlTemplate };

}
