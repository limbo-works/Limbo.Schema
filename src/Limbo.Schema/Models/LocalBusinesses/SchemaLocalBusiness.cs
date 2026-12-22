using System.Collections.Generic;
using Limbo.Schema.Json;
using Limbo.Schema.Models.Addresses;
using Limbo.Schema.Models.Media;
using Limbo.Schema.Models.Organizations;
using Limbo.Schema.Models.Places;
using Newtonsoft.Json;

namespace Limbo.Schema.Models.LocalBusinesses;

/// <summary>
/// A particular physical business or branch of an organization. Examples of <c>LocalBusiness</c> include a restaurant,
/// a particular branch of a restaurant chain, a branch of a bank, a medical practice, a club, a bowling alley, etc.
/// </summary>
/// <see href="https://schema.org/LocalBusiness"/>
public class SchemaLocalBusiness : SchemaThing, IOrganization, IPlaceProperties {

    public new const string Type = "LocalBusiness";

    #region Properties

    /// <summary>
    /// The logo, as an <see cref="SchemaImageObject"/> or a <see cref="SchemaUrl"/>.
    /// </summary>
    /// <see href="https://schema.org/logo"/>
    [JsonProperty("logo", NullValueHandling = NullValueHandling.Ignore)]
    public IImage? Logo { get; set; }

    /// <summary>
    /// The official name of the business, e.g. the registered company name.
    /// </summary>
    /// <see href="https://schema.org/legalName"/>
    [JsonProperty("legalName", NullValueHandling = NullValueHandling.Ignore)]
    public string? LegalName { get; set; }

    /// <summary>
    /// The value-added tax ID, e.g. <c>DK12345678</c> for a Danish CVR number.
    /// </summary>
    /// <see href="https://schema.org/vatID"/>
    [JsonProperty("vatID", NullValueHandling = NullValueHandling.Ignore)]
    public string? VatId { get; set; }

    /// <summary>
    /// The tax or fiscal ID, e.g. a Danish CVR number.
    /// </summary>
    /// <see href="https://schema.org/taxID"/>
    [JsonProperty("taxID", NullValueHandling = NullValueHandling.Ignore)]
    public string? TaxId { get; set; }

    [JsonProperty("telephone", NullValueHandling = NullValueHandling.Ignore)]
    public string? Telephone { get; set; }

    [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
    public string? Email { get; set; }

    /// <see href="https://schema.org/areaServed"/>
    [JsonProperty("areaServed", NullValueHandling = NullValueHandling.Ignore)]
    public IAreaServed? AreaServed { get; set; }

    /// <see href="https://schema.org/knowsAbout"/>
    [JsonProperty("knowsAbout")]
    public SchemaTopicList KnowsAbout { get; set; } = [];

    /// <summary>
    /// The geographic coordinates of the business.
    /// </summary>
    /// <see href="https://schema.org/geo"/>
    [JsonProperty("geo", NullValueHandling = NullValueHandling.Ignore)]
    public SchemaGeoCoordinates? Geo { get; set; }

    /// <see href="https://schema.org/openingHoursSpecification"/>
    [JsonProperty("openingHoursSpecification")]
    public List<SchemaOpeningHoursSpecification> OpeningHoursSpecifications { get; set; } = [];

    [JsonProperty("contactPoint")]
    public List<SchemaContactPoint> ContactPoints { get; set; } = [];

    [JsonProperty("parentOrganization")]
    public SchemaOrganizationList ParentOrganizations { get; set; } = [];

    [JsonProperty("subOrganization")]
    public SchemaOrganizationList SubOrganizations { get; set; } = [];

    [JsonConverter(typeof(SchemaJsonConverter))]
    [JsonProperty("department")]
    public SchemaOrganizationList Departments { get; set; } = [];

    [JsonProperty("address")]
    public SchemaAddressList Addresses { get; set; } = [];

    [JsonProperty("containsPlace")]
    public SchemaPlaceList ContainsPlaces { get; set; } = [];

    #endregion

    #region Constructors

    public SchemaLocalBusiness() : base(Type) { }

    public SchemaLocalBusiness(string type) : base(type) { }

    #endregion

    #region Member methods

    public bool ShouldSerializeKnowsAbout() => ShouldSerialize(KnowsAbout);

    public bool ShouldSerializeOpeningHoursSpecifications() => ShouldSerialize(OpeningHoursSpecifications);

    public bool ShouldSerializeContactPoints() => ShouldSerialize(ContactPoints);

    public bool ShouldSerializeParentOrganizations() => ShouldSerialize(ParentOrganizations);

    public bool ShouldSerializeSubOrganizations() => ShouldSerialize(SubOrganizations);

    public bool ShouldSerializeDepartments() => ShouldSerialize(Departments);

    public bool ShouldSerializeAddresses() => ShouldSerialize(Addresses);

    public bool ShouldSerializeContainsPlaces() => ShouldSerialize(ContainsPlaces);

    #endregion

    #region Static methods

    public static SchemaLocalBusiness Create() {
        return new SchemaLocalBusiness();
    }

    #endregion

}