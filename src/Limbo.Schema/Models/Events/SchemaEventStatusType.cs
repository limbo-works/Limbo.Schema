namespace Limbo.Schema.Models.Events;

/// <summary>
/// Values for <see cref="SchemaEvent.EventStatus"/>.
/// </summary>
/// <see href="https://schema.org/EventStatusType"/>
public static class SchemaEventStatusType {

    public const string EventScheduled = "https://schema.org/EventScheduled";

    public const string EventCancelled = "https://schema.org/EventCancelled";

    public const string EventMovedOnline = "https://schema.org/EventMovedOnline";

    public const string EventPostponed = "https://schema.org/EventPostponed";

    public const string EventRescheduled = "https://schema.org/EventRescheduled";

}
