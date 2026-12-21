using Limbo.Schema.Models.Authors;
using Limbo.Schema.Models.Organizations;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.People;

/// <summary>
/// A person (alive, dead, undead, or fictional).
/// </summary>
/// <see href="https://schema.org/Person"/>
public class SchemaPerson : SchemaThing, IAuthor {

    public new const string Type = "Person";

    [JsonProperty("jobTitle", NullValueHandling = NullValueHandling.Ignore)]
    public string? JobTitle { get; set; }

    [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
    public string? Email { get; set; }

    [JsonProperty("telephone", NullValueHandling = NullValueHandling.Ignore)]
    public string? Telephone { get; set; }

    [JsonProperty("worksFor")]
    public SchemaOrganizationList WorksFor { get; set; } = [];

    [JsonProperty("memberOf")]
    public SchemaOrganizationList MemberOf { get; set; } = [];

    [JsonProperty("knowsAbout")]
    public SchemaTopicList KnowsAbout { get; set; } = [];

    public SchemaPerson() : base(Type) { }

    public bool ShouldSerializeWorksFor() => ShouldSerialize(WorksFor);

    public bool ShouldSerializeMemberOf() => ShouldSerialize(MemberOf);

    public bool ShouldSerializeKnowsAbout() => ShouldSerialize(KnowsAbout);

}