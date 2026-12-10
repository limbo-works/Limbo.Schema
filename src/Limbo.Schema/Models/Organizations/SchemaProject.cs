using Limbo.Schema.Models.Authors;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Organizations;

public class SchemaProject : SchemaOrganization {

    public new const string Type = "Project";

    [JsonProperty("funder")]
    public SchemaAuthorList Funders { get; set; } = [];

    [JsonProperty("member")]
    public SchemaAuthorList Members { get; set; } = [];

    [JsonProperty("contributor")]
    public SchemaAuthorList Contributors { get; set; } = [];

    public SchemaProject() : this(Type) { }

    protected SchemaProject(string type) : base(type) { }

    public bool ShouldSerializeFunders() => ShouldSerialize(Funders);

    public bool ShouldSerializeMembers() => ShouldSerialize(Members);

    public bool ShouldSerializeContributors() => ShouldSerialize(Contributors);

    public static new SchemaProject Create() => new();

}