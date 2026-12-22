namespace Limbo.Schema.Models.Languages;

/// <summary>
/// A list of languages for the <c>inLanguage</c> property, as IETF BCP 47 language codes or <c>Language</c> objects.
/// A list with one language is written as that language alone, e.g. <c>"inLanguage": "da"</c>.
/// </summary>
/// <see cref="ILanguage"/>
/// <see href="https://schema.org/inLanguage"/>
public class SchemaLanguageList : SchemaList<ILanguage> {

    public void Add(string value) {
        base.Add(new SchemaText { Value = value });
    }

}
