using System.Collections.Generic;
using Limbo.Schema.Models.Events;
using Limbo.Schema.Models.Media;
using Limbo.Schema.Models.Organizations;
using Limbo.Schema.Models.People;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Sites;

public sealed class ContentPage(string type) : SitePage(type) {
    [JsonProperty("mentions")] public List<SchemaThing> Mentions { get; } = [];
    public bool ShouldSerializeMentions() => Mentions.Count > 0;
}

public sealed class TopicTerm : SchemaDefinedTerm {
    [JsonProperty("inDefinedTermSet", NullValueHandling = NullValueHandling.Ignore)]
    public SchemaReference? TermSet { get; set; }
}

public sealed class TermSet() : SchemaThing("DefinedTermSet") { }

public sealed class Listing() : SchemaThing("ItemList") {
    [JsonProperty("itemListElement")] public List<ListEntry> Entries { get; } = [];
}

public sealed record ListEntry(
    [property:JsonProperty("position")] int Position,
    [property:JsonProperty("item")] SchemaThing Item
) {
    [JsonProperty("@type")] public string Type => "ListItem";
}

public sealed class LinkedThing(string type) : SchemaThing(type) { }

public sealed class PublicationWork(string type) : SchemaCreativeWork(type) {
    [JsonProperty("alternativeHeadline", NullValueHandling = NullValueHandling.Ignore)] public string? Subtitle { get; set; }
    [JsonProperty("abstract", NullValueHandling = NullValueHandling.Ignore)] public string? Abstract { get; set; }
    [JsonProperty("genre", NullValueHandling = NullValueHandling.Ignore)] public string? Genre { get; set; }
    [JsonProperty("isbn")] public List<string> Isbn { get; } = [];
    [JsonProperty("about")] public List<SchemaDefinedTerm> About { get; } = [];
    [JsonProperty("encoding")] public List<Download> Encodings { get; } = [];
    public bool ShouldSerializeAbout() => About.Count > 0;
    public bool ShouldSerializeIsbn() => Isbn.Count > 0;
    public bool ShouldSerializeEncodings() => Encodings.Count > 0;
}

public sealed class Download : SchemaMediaObject {
    [JsonProperty("contentUrl")] public required string ContentUrl { get; init; }
    [JsonProperty("encodingFormat")] public string Format => "application/pdf";
}

public sealed class Journal() : SchemaCreativeWork("Periodical") {
    [JsonProperty("issn")] public required string Issn { get; init; }
}

public class SchemaProject(string type = "Project") : SchemaOrganization(type) {
    [JsonProperty("member")] public List<SchemaPerson> Members { get; } = [];
    [JsonProperty("funder")] public List<SchemaOrganization> Funders { get; } = [];
    [JsonProperty("keywords")] public List<string> Topics { get; } = [];
    public bool ShouldSerializeMembers() => Members.Count > 0;
    public bool ShouldSerializeFunders() => Funders.Count > 0;
    public bool ShouldSerializeTopics() => Topics.Count > 0;
}

public sealed class ResearchProject() : SchemaProject("ResearchProject") { }

public sealed class PublicEvent : SchemaEvent {
    [JsonProperty("location")] public new List<ILocation> Location { get; } = [];
    public bool ShouldSerializeLocation() => Location.Count > 0;
    [JsonProperty("eventStatus", NullValueHandling = NullValueHandling.Ignore)] public string? Status { get; set; }
    [JsonProperty("eventAttendanceMode", NullValueHandling = NullValueHandling.Ignore)] public string? AttendanceMode { get; set; }
}

public sealed class OnlineLocation() : SchemaThing("VirtualLocation"), ILocation { }

public sealed class SourceDate : SchemaDataType, IDate {
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public SourceDate(string value) : base(value) { }
}
