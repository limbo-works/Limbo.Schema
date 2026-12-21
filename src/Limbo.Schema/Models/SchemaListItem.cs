using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// An item in a list, e.g. a step in a breadcrumb trail. Use <see cref="SchemaThing.Name"/> and
/// <see cref="SchemaThing.Url"/> for simple link lists, or <see cref="Item"/> for the thing the entry refers to.
/// </summary>
/// <see href="https://schema.org/ListItem"/>
public class SchemaListItem : SchemaThing, IItemListElement {

    public new const string Type = "ListItem";

    /// <summary>
    /// The position of the item in the list, starting at 1.
    /// </summary>
    [JsonProperty("position", NullValueHandling = NullValueHandling.Ignore)]
    public int? Position { get; set; }

    /// <summary>
    /// The thing the list item refers to: a thing, a reference to one, or a URL.
    /// </summary>
    [JsonProperty("item", NullValueHandling = NullValueHandling.Ignore)]
    public IItem? Item { get; set; }

    public SchemaListItem() : base(Type) { }

    public static SchemaListItem Create() => new();

}
