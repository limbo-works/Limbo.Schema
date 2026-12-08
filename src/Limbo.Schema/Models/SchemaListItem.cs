using Newtonsoft.Json;

namespace Limbo.Schema.Models;

public class SchemaListItem : SchemaThing {

    public new const string Type = "ListItem";

    [JsonProperty("position", NullValueHandling = NullValueHandling.Ignore)]
    public int? Position { get; set; }

    [JsonProperty("item", NullValueHandling = NullValueHandling.Ignore)]
    public SchemaThing? Item { get; set; }

    public SchemaListItem() : base(Type) { }

    public static SchemaListItem Create() => new();

}