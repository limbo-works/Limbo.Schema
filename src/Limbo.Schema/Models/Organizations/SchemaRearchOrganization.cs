namespace Limbo.Schema.Models.Organizations;

/// <summary>
/// An organization that conducts research.
/// </summary>
/// <see href="https://schema.org/ResearchOrganization"/>
public class SchemaResearchOrganization : SchemaOrganization {

    public new const string Type = "ResearchOrganization";

    public SchemaResearchOrganization() : base(Type) { }

    public static new SchemaResearchOrganization Create() {
        return new SchemaResearchOrganization();
    }

}