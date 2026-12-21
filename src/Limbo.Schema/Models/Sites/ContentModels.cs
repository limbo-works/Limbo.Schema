using System.Collections.Generic;
using Limbo.Schema.Models.Events;
using Limbo.Schema.Models.Media;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Sites;

public sealed class ContentPage(string type) : SitePage(type) {
    [JsonProperty("mentions")] public List<SchemaThing> Mentions { get; } = [];
    public bool ShouldSerializeMentions() => Mentions.Count > 0;
}

public sealed class TopicTerm : SchemaDefinedTerm {
    // Alias kept for existing callers; the value is serialized by SchemaDefinedTerm.InDefinedTermSet.
    [JsonIgnore] public SchemaReference? TermSet {
        get => InDefinedTermSet as SchemaReference;
        set => InDefinedTermSet = value;
    }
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
    // Hides SchemaCreativeWork.About to keep the existing array output and List<SchemaDefinedTerm> API.
    [JsonProperty("about")] public new List<SchemaDefinedTerm> About { get; } = [];
    [JsonProperty("encoding")] public List<Download> Encodings { get; } = [];
    public new bool ShouldSerializeAbout() => About.Count > 0;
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

public sealed class PublicEvent : SchemaEvent {
    [JsonProperty("location")] public new List<ILocation> Location { get; } = [];
    public bool ShouldSerializeLocation() => Location.Count > 0;
    // Aliases kept for existing callers; the values are serialized by SchemaEvent.
    [JsonIgnore] public string? Status { get => EventStatus; set => EventStatus = value; }
    [JsonIgnore] public string? AttendanceMode { get => EventAttendanceMode; set => EventAttendanceMode = value; }
}

public sealed class OnlineLocation() : SchemaThing("VirtualLocation"), ILocation { }

/// <summary>
/// A date or date-time already formatted by the source system, written as given. Accepts ISO 8601 with reduced
/// precision as schema.org allows: <c>2024</c>, <c>2024-05</c>, <c>2024-05-17</c> or a full date-time with offset.
/// </summary>
public sealed partial class SourceDate : SchemaDataType, IDate {

    /// <exception cref="System.ArgumentException">The value is not an ISO 8601 date or date-time.</exception>
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public SourceDate(string value) : base(Validate(value)) { }

    private static string Validate(string value) {
        if (value is null || !Iso8601Regex().IsMatch(value)) {
            throw new System.ArgumentException($"'{value}' is not an ISO 8601 date or date-time.", nameof(value));
        }
        return value;
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"^\d{4}(-\d{2}(-\d{2}(T\d{2}:\d{2}(:\d{2}(\.\d+)?)?(Z|[+-]\d{2}:\d{2})?)?)?)?$")]
    private static partial System.Text.RegularExpressions.Regex Iso8601Regex();
}
