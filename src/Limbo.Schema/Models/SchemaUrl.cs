using System.Diagnostics.CodeAnalysis;
using Limbo.Schema.Models.Addresses;
using Limbo.Schema.Models.Keywords;
using Limbo.Schema.Models.Media;

namespace Limbo.Schema.Models;

/// <summary>
/// A URL value, written as a plain JSON string.
/// </summary>
/// <see href="https://schema.org/URL"/>
public class SchemaUrl : SchemaDataType, IAddress, IKeyword, IPartOf, ITarget, IMainEntity, IImage, ITopic, IDefinedTermSet, IItem {

    public SchemaUrl() { }

    [SetsRequiredMembers]
    public SchemaUrl(string value) {
        Value = value;
    }

    public static implicit operator SchemaUrl(string value) => new() { Value = value };

}