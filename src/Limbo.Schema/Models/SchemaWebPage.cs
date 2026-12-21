using Limbo.Schema.Models.Media;
using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// A web page.
/// </summary>
/// <see href="https://schema.org/WebPage"/>
public class SchemaWebPage : SchemaCreativeWork {

    public new const string Type = "WebPage";

    #region Properties

    /// <summary>
    /// The primary entity described in the page, e.g. an item list, an article or a reference to one.
    /// </summary>
    /// <see href="https://schema.org/mainEntity"/>
    [JsonProperty("mainEntity", NullValueHandling = NullValueHandling.Ignore)]
    public IThing? MainEntity { get; set; }

    /// <summary>
    /// The breadcrumb trail of the page, typically a reference to a <see cref="SchemaBreadcrumbList"/>.
    /// </summary>
    /// <see href="https://schema.org/breadcrumb"/>
    [JsonProperty("breadcrumb", NullValueHandling = NullValueHandling.Ignore)]
    public IThing? Breadcrumb { get; set; }

    /// <summary>
    /// The image that is most representative of the page.
    /// </summary>
    /// <see href="https://schema.org/primaryImageOfPage"/>
    [JsonProperty("primaryImageOfPage", NullValueHandling = NullValueHandling.Ignore)]
    public IImage? PrimaryImageOfPage { get; set; }

    /// <summary>
    /// The most significant URLs on the page.
    /// </summary>
    /// <see href="https://schema.org/significantLink"/>
    [JsonProperty("significantLink")]
    public SchemaUrlList SignificantLinks { get; set; } = [];

    #endregion

    #region Constructors

    public SchemaWebPage() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaWebPage(string type) : base(type) { }

    #endregion

    #region Member methods

    public bool ShouldSerializeSignificantLinks() => ShouldSerialize(SignificantLinks);

    #endregion

    #region Static methods

    public static new SchemaWebPage Create() {
        return new SchemaWebPage();
    }

    #endregion

}
