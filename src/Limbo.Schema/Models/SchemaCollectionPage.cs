namespace Limbo.Schema.Models;

/// <summary>
/// Web page type: collection page, e.g. a list of articles, services or employees.
/// </summary>
/// <see href="https://schema.org/CollectionPage"/>
public class SchemaCollectionPage : SchemaWebPage {

    public new const string Type = "CollectionPage";

    public SchemaCollectionPage() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaCollectionPage(string type) : base(type) { }

    public static new SchemaCollectionPage Create() => new();

}
