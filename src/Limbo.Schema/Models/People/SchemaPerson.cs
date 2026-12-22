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

    /// <summary>
    /// The given name (first name) of the person.
    /// </summary>
    /// <see href="https://schema.org/givenName"/>
    [JsonProperty("givenName", NullValueHandling = NullValueHandling.Ignore)]
    public string? GivenName { get; set; }

    /// <summary>
    /// The family name (last name) of the person.
    /// </summary>
    /// <see href="https://schema.org/familyName"/>
    [JsonProperty("familyName", NullValueHandling = NullValueHandling.Ignore)]
    public string? FamilyName { get; set; }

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