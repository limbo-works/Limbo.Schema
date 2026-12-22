namespace Limbo.Schema.Models.Places;

/// <summary>
/// A geographical region, typically under the jurisdiction of a particular government.
/// </summary>
/// <see href="https://schema.org/AdministrativeArea"/>
public class SchemaAdministrativeArea : SchemaPlace {

    public new const string Type = "AdministrativeArea";

    public SchemaAdministrativeArea() : base(Type) { }

    protected SchemaAdministrativeArea(string type) : base(type) { }

}
