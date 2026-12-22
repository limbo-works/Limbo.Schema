namespace Limbo.Schema.Models.Places;

/// <summary>
/// A geographical region, typically under the jurisdiction of a particular government.
/// </summary>
/// <see href="https://schema.org/AdministrativeArea"/>
public class SchemaAdministrativeArea : SchemaPlace {

    /// <summary>
    /// The schema.org type, <c>AdministrativeArea</c>.
    /// </summary>
    public new const string Type = "AdministrativeArea";

    /// <summary>
    /// Initializes a new instance.
    /// </summary>
    public SchemaAdministrativeArea() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <param name="type">The schema.org type, e.g. <c>Country</c>.</param>
    /// <remarks>Intended for use by derived types, such as <see cref="SchemaCountry"/>.</remarks>
    protected SchemaAdministrativeArea(string type) : base(type) { }

}
