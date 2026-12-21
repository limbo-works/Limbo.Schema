using System.Collections.Generic;

namespace Limbo.Schema.Models;

/// <summary>
/// A list of URLs, e.g. for <c>sameAs</c> and <c>significantLink</c>. A single URL is written as a string rather than
/// an array.
/// </summary>
/// <see cref="SchemaUrl"/>
/// <see href="https://schema.org/URL"/>
public class SchemaUrlList : SchemaList<SchemaUrl> {

    public SchemaUrlList() { }

    public SchemaUrlList(IEnumerable<SchemaUrl> items) : base(items) { }

    public SchemaUrlList(SchemaUrl item) {
        Add(item);
    }

    public static implicit operator SchemaUrlList(SchemaUrl item) => new(item);

    public static implicit operator SchemaUrlList(string url) => new(new SchemaUrl(url));

}