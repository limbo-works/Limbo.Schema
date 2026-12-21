using System.Diagnostics.CodeAnalysis;
using Limbo.Schema.Models.Addresses;
using Limbo.Schema.Models.Keywords;
using Limbo.Schema.Models.Languages;
using Limbo.Schema.Models.Media;

namespace Limbo.Schema.Models;

/// <summary>
/// A text value, written as a plain JSON string.
/// </summary>
/// <see href="https://schema.org/Text"/>
public class SchemaText : SchemaDataType, IAddress, ICaption, IKeyword, ILanguage, ITopic {

    public SchemaText() { }

    [SetsRequiredMembers]
    public SchemaText(string value) {
        Value = value;
    }

    public static implicit operator SchemaText(string value) => new() { Value = value };

}