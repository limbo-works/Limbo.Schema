using System.Collections.Generic;
using Limbo.Schema.Json;
using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// A list that is written as a JSON array when it has several items, and as a single value when it has exactly one.
/// schema.org allows any property to have one or more values.
/// </summary>
/// <see href="https://schema.org/docs/datamodel.html"/>
[JsonConverter(typeof(SchemaJsonConverter))]
public class SchemaList<T> : List<T> {

    public SchemaList() { }

    public SchemaList(IEnumerable<T> items) {
        AddRange(items);
    }

}