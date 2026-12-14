namespace Limbo.Schema.Models.Organizations;

public class SchemaResearchProject : SchemaProject {

    public new const string Type = "ResearchProject";

    public SchemaResearchProject() : base(Type) { }

    public static new SchemaResearchProject Create() => new();

}