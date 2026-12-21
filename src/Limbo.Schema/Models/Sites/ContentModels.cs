using System.Collections.Generic;
using Limbo.Schema.Models.Events;
using Limbo.Schema.Models.Media;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Sites;

/// <summary>
/// A site page with a custom schema type and a list of entities it <c>mentions</c>.
/// </summary>
/// <seealso cref="SitePage"/>
/// <see href="https://schema.org/WebPage"/>
/// <see href="https://schema.org/mentions"/>
public sealed class ContentPage(string type) : SitePage(type) {
    [JsonProperty("mentions")] public List<SchemaThing> Mentions { get; } = [];
    public bool ShouldSerializeMentions() => Mentions.Count > 0;
}

/// <summary>
/// A defined term used as a topic. <c>TermSet</c> is an alias for <see cref="SchemaDefinedTerm.InDefinedTermSet"/>.
/// </summary>
/// <see href="https://schema.org/DefinedTerm"/>
public sealed class TopicTerm : SchemaDefinedTerm {
    // Alias kept for existing callers; the value is serialized by SchemaDefinedTerm.InDefinedTermSet.
    [JsonIgnore] public SchemaReference? TermSet {
        get => InDefinedTermSet as SchemaReference;
        set => InDefinedTermSet = value;
    }
}

/// <summary>
/// A defined term set with only the common <c>Thing</c> properties.
/// </summary>
/// <seealso cref="SchemaDefinedTermSet"/>
/// <see href="https://schema.org/DefinedTermSet"/>
public sealed class TermSet() : SchemaThing("DefinedTermSet") { }

/// <summary>
/// An item list of <see cref="ListEntry"/> items.
/// </summary>
/// <seealso cref="SchemaItemList"/>
/// <see href="https://schema.org/ItemList"/>
public sealed class Listing() : SchemaThing("ItemList") {
    [JsonProperty("itemListElement")] public List<ListEntry> Entries { get; } = [];
}

/// <summary>
/// An entry in a <see cref="Listing"/>: a position and the item at that position.
/// </summary>
/// <seealso cref="SchemaListItem"/>
/// <see href="https://schema.org/ListItem"/>
public sealed record ListEntry(
    [property:JsonProperty("position")] int Position,
    [property:JsonProperty("item")] SchemaThing Item
) {
    [JsonProperty("@type")] public string Type => "ListItem";
}

/// <summary>
/// A thing of any schema type with only the common <c>Thing</c> properties, e.g. to link to an entity by type, name and
/// URL.
/// </summary>
/// <see href="https://schema.org/Thing"/>
public sealed class LinkedThing(string type) : SchemaThing(type) { }

/// <summary>
/// A publication of any creative work type, e.g. a book, chapter or thesis, with subtitle, abstract, genre, ISBN,
/// subjects and downloads.
/// </summary>
/// <see href="https://schema.org/CreativeWork"/>
/// <see href="https://schema.org/encoding"/>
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

/// <summary>
/// A downloadable PDF file of a publication, for the <c>encoding</c> property.
/// </summary>
/// <see href="https://schema.org/MediaObject"/>
/// <see href="https://schema.org/encoding"/>
public sealed class Download : SchemaMediaObject {
    [JsonProperty("contentUrl")] public required string ContentUrl { get; init; }
    [JsonProperty("encodingFormat")] public string Format => "application/pdf";
}

/// <summary>
/// A journal or other periodical, identified by its ISSN.
/// </summary>
/// <see href="https://schema.org/Periodical"/>
/// <see href="https://schema.org/issn"/>
public sealed class Journal() : SchemaCreativeWork("Periodical") {
    [JsonProperty("issn")] public required string Issn { get; init; }
}

/// <summary>
/// An event that can have several locations, physical and online. <c>Status</c> and <c>AttendanceMode</c> are aliases
/// for <see cref="SchemaEvent.EventStatus"/> and <see cref="SchemaEvent.EventAttendanceMode"/>.
/// </summary>
/// <see href="https://schema.org/Event"/>
public sealed class PublicEvent : SchemaEvent {
    [JsonProperty("location")] public new List<ILocation> Location { get; } = [];
    public bool ShouldSerializeLocation() => Location.Count > 0;
    // Aliases kept for existing callers; the values are serialized by SchemaEvent.
    [JsonIgnore] public string? Status { get => EventStatus; set => EventStatus = value; }
    [JsonIgnore] public string? AttendanceMode { get => EventAttendanceMode; set => EventAttendanceMode = value; }
}

/// <summary>
/// An online location for attending events.
/// </summary>
/// <seealso cref="Places.SchemaVirtualLocation"/>
/// <see href="https://schema.org/VirtualLocation"/>
public sealed class OnlineLocation() : SchemaThing("VirtualLocation"), ILocation { }

/// <summary>
/// A date or date-time already formatted by the source system, written as given. Accepts ISO 8601 with reduced
/// precision as schema.org allows: <c>2024</c>, <c>2024-05</c>, <c>2024-05-17</c> or a full date-time with offset.
/// </summary>
/// <see href="https://schema.org/Date"/>
/// <see href="https://schema.org/DateTime"/>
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
