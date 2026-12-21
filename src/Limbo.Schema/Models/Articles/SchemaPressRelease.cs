using Newtonsoft.Json;

namespace Limbo.Schema.Models.Articles;

/// <summary>
/// A press release. schema.org has no PressRelease type, so this is a <c>NewsArticle</c> whose <c>genre</c> says
/// it is a press release.
/// </summary>
/// <see href="https://schema.org/NewsArticle"/>
/// <see href="https://schema.org/genre"/>
public class SchemaPressRelease : SchemaNewsArticle {

    /// <summary>
    /// The default value of <see cref="Genre"/>.
    /// </summary>
    public const string DefaultGenre = "Press release";

    /// <summary>
    /// The genre, <see cref="DefaultGenre"/> unless set, e.g. to a localized label such as <c>Pressemeddelelse</c>.
    /// </summary>
    [JsonProperty("genre", NullValueHandling = NullValueHandling.Ignore)]
    public string? Genre { get; set; } = DefaultGenre;

    public static new SchemaPressRelease Create() => new();

}
