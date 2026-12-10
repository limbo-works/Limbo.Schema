using Limbo.Schema.Models.Authors;
using Limbo.Schema.Models.Organizations;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.People;

public class SchemaPerson : SchemaThing, IAuthor {

    public new const string Type = "Person";

    [JsonProperty("telephone", NullValueHandling = NullValueHandling.Ignore)]
    public string? Telephone { get; set; }

    [JsonProperty("jobTitle", NullValueHandling = NullValueHandling.Ignore)]
    public string? JobTitle { get; set; }

    [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
    public string? Email { get; set; }

    [JsonProperty("worksFor")]
    public SchemaOrganizationList WorksFor { get; set; } = [];

    [JsonProperty("memberOf")]
    public SchemaOrganizationList MemberOf { get; set; } = [];
    public SchemaPerson() : base(Type) { }
    public bool ShouldSerializeWorksFor() => ShouldSerialize(WorksFor);
    public bool ShouldSerializeMemberOf() => ShouldSerialize(MemberOf);

    [JsonProperty("knowsAbout")]
    public SchemaTopicList KnowsAbout { get; set; } = [];

    public bool ShouldSerializeKnowsAbout() => ShouldSerialize(KnowsAbout);

}