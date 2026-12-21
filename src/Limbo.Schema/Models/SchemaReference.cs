using System.Diagnostics.CodeAnalysis;
using Limbo.Schema.Models.Authors;
using Limbo.Schema.Models.Organizations;
using Limbo.Schema.Models.Publishers;
using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// A reference to an entity described elsewhere, e.g. in the same <c>@graph</c>, written as an object with only an
/// <c>@id</c>.
/// </summary>
/// <see href="https://www.w3.org/TR/json-ld11/#node-identifiers"/>
public class SchemaReference : IAuthor, IOrganizer, IPartOf, IPublisher, IMainEntity, IOrganization, IDefinedTermSet, IThing, IItem {

    [JsonProperty("@id")]
    public required string Id { get; set; }

    public SchemaReference() { }

    [SetsRequiredMembers]
    public SchemaReference(string id) {
        Id = id;
    }

}