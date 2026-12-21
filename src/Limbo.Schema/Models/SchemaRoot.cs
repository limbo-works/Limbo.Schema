using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Limbo.Schema.Models;

/// <summary>
/// The root of a JSON-LD script: wraps a <see cref="SchemaThing"/> and adds <c>@context</c> when rendered by
/// <see cref="GetInnerHtml"/>.
/// </summary>
/// <see href="https://www.w3.org/TR/json-ld11/#the-context"/>
/// <see href="https://schema.org/docs/gs.html"/>
public class SchemaRoot {

    public string? Hid { get; set; }

    public required SchemaThing Value { get; set; }

    public SchemaRoot() { }

    [SetsRequiredMembers]
    public SchemaRoot(string hid, SchemaThing value) {
        Hid = hid;
        Value = value;
    }

    public string GetInnerHtml() {
        JObject json = JObject.FromObject(Value);
        json.AddFirst(new JProperty("@context", "http://schema.org"));
        return json.ToString(Formatting.Indented);
    }

}