using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Limbo.Schema.Models;

/// <summary>
/// A JSON-LD <c>@graph</c>: several top-level entities in one script, which can refer to each other by <c>@id</c>.
/// </summary>
/// <see href="https://www.w3.org/TR/json-ld11/#graph-objects"/>
/// <see href="https://schema.org/docs/datamodel.html"/>
public class SchemaGraph : SchemaObject {

    /// <summary>
    /// The JSON-LD context, <c>https://schema.org</c>.
    /// </summary>
    [JsonProperty("@context", Order = -1)]
    public string Context => "https://schema.org";

    /// <summary>
    /// The top-level entities of the graph.
    /// </summary>
    [JsonProperty("@graph")]
    public List<SchemaThing> Items { get; } = [];

    /// <summary>
    /// Initializes a new, empty graph.
    /// </summary>
    public SchemaGraph() { }

    /// <summary>
    /// Initializes a new graph with the specified entities.
    /// </summary>
    /// <param name="items">The top-level entities of the graph.</param>
    public SchemaGraph(IEnumerable<SchemaThing> items) {
        Items.AddRange(items);
    }

    /// <summary>
    /// Returns the graph as JSON for the inner HTML of a <c>&lt;script type="application/ld+json"&gt;</c> element.
    /// Every <c>&lt;</c> is written as <c>\u003c</c>, so text in the graph can't close the script element early (e.g.
    /// <c>&lt;/script&gt;</c>) or open an HTML comment. In JSON, <c>&lt;</c> can only occur inside string values, where
    /// <c>\u003c</c> is the same character, so the JSON stays valid. Other characters, such as <c>&amp;</c> in URLs,
    /// are written as they are.
    /// </summary>
    /// <param name="formatting">The formatting of the JSON.</param>
    public string GetInnerHtml(Formatting formatting = Formatting.Indented) {
        return GetInnerHtml(ToJson(), formatting);
    }

    /// <summary>
    /// Returns the graph as a <see cref="JObject"/>, e.g. to adjust it before writing it with
    /// <see cref="GetInnerHtml(JToken, Formatting)"/>.
    /// </summary>
    public JObject ToJson() {
        return JObject.FromObject(this);
    }

    /// <summary>
    /// Returns <paramref name="json"/> for the inner HTML of a <c>&lt;script type="application/ld+json"&gt;</c>
    /// element, with every <c>&lt;</c> written as <c>\u003c</c>, as in <see cref="GetInnerHtml(Formatting)"/>.
    /// </summary>
    /// <param name="json">The JSON-LD, e.g. from <see cref="ToJson"/>.</param>
    /// <param name="formatting">The formatting of the JSON.</param>
    public static string GetInnerHtml(JToken json, Formatting formatting = Formatting.Indented) {
        return json.ToString(formatting).Replace("<", "\\u003c");
    }

}
