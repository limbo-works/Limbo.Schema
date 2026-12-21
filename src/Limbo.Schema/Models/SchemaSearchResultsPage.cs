namespace Limbo.Schema.Models;

/// <summary>
/// Web page type: search results page.
/// </summary>
/// <see href="https://schema.org/SearchResultsPage"/>
public class SchemaSearchResultsPage : SchemaWebPage {

    public new const string Type = "SearchResultsPage";

    public SchemaSearchResultsPage() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaSearchResultsPage(string type) : base(type) { }

    public static new SchemaSearchResultsPage Create() => new();

}
