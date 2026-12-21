namespace Limbo.Schema.Models;

/// <summary>
/// Web page type: profile page, about a person or organization.
/// </summary>
/// <see href="https://schema.org/ProfilePage"/>
public class SchemaProfilePage : SchemaWebPage {

    public new const string Type = "ProfilePage";

    public SchemaProfilePage() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaProfilePage(string type) : base(type) { }

    public static new SchemaProfilePage Create() => new();

}
