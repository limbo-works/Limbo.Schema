using System.Collections.Generic;
using Newtonsoft.Json;

namespace Limbo.Schema.Models;

public class SchemaItemList : SchemaThing {

    public new const string Type = "ItemList";

    [JsonProperty("itemListElement")]
    public List<IItemListElement> ItemListElements { get; set; } = [];

    [JsonProperty("numberOfItems", NullValueHandling = NullValueHandling.Ignore)]
    public int? NumberOfItems { get; set; }

    public SchemaItemList() : this(Type) { }

    protected SchemaItemList(string type) : base(type) { }

    public bool ShouldSerializeItemListElements() =>
        ShouldSerialize(ItemListElements);

    public static SchemaItemList Create() => new();

}