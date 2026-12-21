namespace Limbo.Schema.Models.Organizations;

/// <summary>
/// A research project.
/// </summary>
/// <see href="https://schema.org/ResearchProject"/>
public class SchemaResearchProject : SchemaProject {

    public new const string Type = "ResearchProject";

    public SchemaResearchProject() : base(Type) { }

    public static new SchemaResearchProject Create() => new();

}