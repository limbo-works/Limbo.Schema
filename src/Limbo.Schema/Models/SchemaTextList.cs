using System.Collections.Generic;

namespace Limbo.Schema.Models;

/// <summary>
/// A list of text values, e.g. for <c>alternateName</c>. A single value is written as a string rather than an array.
/// </summary>
/// <see cref="SchemaText"/>
/// <see href="https://schema.org/Text"/>
public class SchemaTextList : SchemaList<SchemaText> {

    public SchemaTextList() { }

    public SchemaTextList(IEnumerable<SchemaText> items) : base(items) { }

    public SchemaTextList(SchemaText item) {
        Add(item);
    }

    public static implicit operator SchemaTextList(SchemaText item) => new(item);

    public static implicit operator SchemaTextList(string text) => new(new SchemaText(text));

}