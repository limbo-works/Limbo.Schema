using Limbo.Schema.Models.Authors;
using Limbo.Schema.Models.Keywords;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Organizations;

/// <summary>
/// An enterprise (potentially individual but typically collaborative), planned to achieve a particular aim.
/// </summary>
/// <see href="https://schema.org/Project"/>
public class SchemaProject : SchemaOrganization, IHasKeywords {

    public new const string Type = "Project";

    [JsonProperty("funder")]
    public SchemaAuthorList Funders { get; set; } = [];

    [JsonProperty("member")]
    public SchemaAuthorList Members { get; set; } = [];

    [JsonProperty("keywords")]
    public SchemaKeywordList Keywords { get; set; } = [];

    public SchemaProject() : this(Type) { }

    protected SchemaProject(string type) : base(type) { }

    public bool ShouldSerializeFunders() => ShouldSerialize(Funders);

    public bool ShouldSerializeMembers() => ShouldSerialize(Members);

    public bool ShouldSerializeKeywords() => ShouldSerialize(Keywords);

    public static new SchemaProject Create() => new();

}