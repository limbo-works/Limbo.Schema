using System.Collections.Generic;

namespace Limbo.Schema.Models.Languages;

/// <summary>
/// A list of languages for the <c>inLanguage</c> property, as IETF BCP 47 language codes or <c>Language</c> objects.
/// </summary>
/// <see cref="ILanguage"/>
/// <see href="https://schema.org/inLanguage"/>
public class SchemaLanguageList : List<ILanguage> {

    public void Add(string value) {
        base.Add(new SchemaText { Value = value });
    }

}