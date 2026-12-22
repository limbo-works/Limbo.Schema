namespace Limbo.Schema.Models.Places;

/// <summary>
/// A country.
/// </summary>
/// <see href="https://schema.org/Country"/>
public class SchemaCountry : SchemaAdministrativeArea {

    public new const string Type = "Country";

    #region Constructors

    public SchemaCountry() : base(Type) { }

    #endregion

    #region Static methods

    public static SchemaCountry Create(string? name = null) {
        return new SchemaCountry { Name = name };
    }

    #endregion

}
