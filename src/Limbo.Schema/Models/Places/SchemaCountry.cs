namespace Limbo.Schema.Models.Places;

/// <summary>
/// A country, e.g. as the <c>areaServed</c> of an organization or service.
/// </summary>
/// <see href="https://schema.org/Country"/>
public class SchemaCountry : SchemaAdministrativeArea {

    /// <summary>
    /// The schema.org type, <c>Country</c>.
    /// </summary>
    public new const string Type = "Country";

    #region Constructors

    /// <summary>
    /// Initializes a new instance without a name.
    /// </summary>
    public SchemaCountry() : base(Type) { }

    #endregion

    #region Static methods

    /// <summary>
    /// Returns a new instance with the specified name, e.g. <c>Danmark</c>.
    /// </summary>
    /// <param name="name">The name of the country, or <c>null</c> for none.</param>
    public static SchemaCountry Create(string? name = null) {
        return new SchemaCountry { Name = name };
    }

    #endregion

}
