using System.Collections.Generic;
using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// A JSON-LD <c>@graph</c>: several top-level entities in one script, which can refer to each other by <c>@id</c>.
/// </summary>
/// <see href="https://www.w3.org/TR/json-ld11/#graph-objects"/>
/// <see href="https://schema.org/docs/datamodel.html"/>
public class SchemaGraph : SchemaObject {

    [JsonProperty("@graph")]
    public List<SchemaThing> Items { get; } = [];

}