using System.Diagnostics.CodeAnalysis;
using Limbo.Schema.Json;
using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// Base class for schema.org data types, such as text, URLs and dates, which are written as plain JSON values rather
/// than objects.
/// </summary>
/// <see href="https://schema.org/DataType"/>
[JsonConverter(typeof(SchemaJsonConverter))]
public abstract class SchemaDataType {

    public required string Value { get; set; }

    protected SchemaDataType() { }

    [SetsRequiredMembers]
    protected SchemaDataType(string value) {
        Value = value;
    }

}