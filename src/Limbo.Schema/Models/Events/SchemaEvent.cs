using Limbo.Schema.Models.Keywords;
using Limbo.Schema.Models.Languages;
using Limbo.Schema.Models.Offers;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.Events;

/// <summary>
/// An event happening at a certain time and location, such as a concert, lecture, or festival.
/// </summary>
/// <see href="https://schema.org/Event"/>
public class SchemaEvent : SchemaThing, IHasKeywords {

    public new const string Type = "Event";

    #region Properties

    /// <summary>
    /// The start date and time of the item.
    /// </summary>
    [JsonProperty("startDate", NullValueHandling = NullValueHandling.Ignore)]
    public IDate? StartDate { get; set; }

    /// <summary>
    /// The end date and time of the item.
    /// </summary>
    [JsonProperty("endDate", NullValueHandling = NullValueHandling.Ignore)]
    public IDate? EndDate { get; set; }

    /// <summary>
    /// The location of, for example, where an event is happening, where an organization is located, or where an action takes place.
    /// </summary>
    [JsonProperty("location", NullValueHandling = NullValueHandling.Ignore)]
    public ILocation? Location { get; set; }

    /// <summary>
    /// An organizer of an Event.
    /// </summary>
    [JsonProperty("organizer", NullValueHandling = NullValueHandling.Ignore)]
    public IOrganizer? Organizer { get; set; }

    /// <summary>
    /// The language of the content or performance or used in an action.
    /// </summary>
    [JsonProperty("inLanguage")]
    public SchemaLanguageList InLanguages { get; set; } = [];

    /// <summary>
    /// Keywords or tags used to describe some item.
    /// </summary>
    [JsonProperty("keywords")]
    public SchemaKeywordList Keywords { get; set; } = [];

    /// <summary>
    /// The status of the event, e.g. <see cref="SchemaEventStatusType.EventScheduled"/>.
    /// </summary>
    /// <see href="https://schema.org/eventStatus"/>
    [JsonProperty("eventStatus", NullValueHandling = NullValueHandling.Ignore)]
    public string? EventStatus { get; set; }

    /// <summary>
    /// Whether the event happens online, offline or both, e.g. <see cref="SchemaEventAttendanceMode.OfflineEventAttendanceMode"/>.
    /// </summary>
    /// <see href="https://schema.org/eventAttendanceMode"/>
    [JsonProperty("eventAttendanceMode", NullValueHandling = NullValueHandling.Ignore)]
    public string? EventAttendanceMode { get; set; }

    /// <summary>
    /// Offers to attend the event, e.g. the ticket price.
    /// </summary>
    /// <see href="https://schema.org/offers"/>
    [JsonProperty("offers")]
    public SchemaList<SchemaOffer> Offers { get; set; } = [];

    /// <summary>
    /// The total number of people who can attend the event, e.g. the number of seats.
    /// </summary>
    /// <see href="https://schema.org/maximumAttendeeCapacity"/>
    [JsonProperty("maximumAttendeeCapacity", NullValueHandling = NullValueHandling.Ignore)]
    public int? MaximumAttendeeCapacity { get; set; }

    /// <summary>
    /// The number of attendee places that are still available.
    /// </summary>
    /// <see href="https://schema.org/remainingAttendeeCapacity"/>
    [JsonProperty("remainingAttendeeCapacity", NullValueHandling = NullValueHandling.Ignore)]
    public int? RemainingAttendeeCapacity { get; set; }

    #endregion

    #region Constructors

    public SchemaEvent() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaEvent(string type) : base(type) { }

    #endregion

    #region Member methods

    public bool ShouldSerializeOffers() => ShouldSerialize(Offers);

    public bool ShouldSerializeInLanguages() {
        return InLanguages.Count > 0;
    }

    public bool ShouldSerializeKeywords() {
        return Keywords.Count > 0;
    }

    #endregion

    #region Static methods

    public static SchemaEvent Create() {
        return new SchemaEvent();
    }

    #endregion

}