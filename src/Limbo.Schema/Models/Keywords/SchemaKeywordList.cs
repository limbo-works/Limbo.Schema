using System.Collections.Generic;

namespace Limbo.Schema.Models.Keywords;

/// <summary>
/// A list of keywords or tags for the <c>keywords</c> property, as text or URLs.
/// </summary>
/// <see cref="IKeyword"/>
/// <see href="https://schema.org/keywords"/>
public class SchemaKeywordList : List<IKeyword> {

    public void Add(string value) {
        base.Add(new SchemaText { Value = value });
    }

    public void AddRange(IEnumerable<string> values) {
        foreach (string value in values) Add(value);
    }

}