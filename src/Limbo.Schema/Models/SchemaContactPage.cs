namespace Limbo.Schema.Models;

/// <summary>
/// Web page type: contact page.
/// </summary>
/// <see href="https://schema.org/ContactPage"/>
public class SchemaContactPage : SchemaWebPage {

    public new const string Type = "ContactPage";

    public SchemaContactPage() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaContactPage(string type) : base(type) { }

    public static new SchemaContactPage Create() => new();

}
