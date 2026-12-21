namespace Limbo.Schema.Models.Offers;

/// <summary>
/// An item list of offers, e.g. the services a business provides. Add <see cref="SchemaOffer"/> items to
/// <see cref="SchemaItemList.ItemListElements"/>.
/// </summary>
/// <see href="https://schema.org/OfferCatalog"/>
public class SchemaOfferCatalog : SchemaItemList {

    public new const string Type = "OfferCatalog";

    public SchemaOfferCatalog() : base(Type) { }

    public static new SchemaOfferCatalog Create() => new();

}
