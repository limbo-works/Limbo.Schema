using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// A set of defined terms, e.g. a set of categories, a classification scheme, a glossary or a dictionary.
/// </summary>
/// <see href="https://schema.org/DefinedTermSet"/>
public class SchemaDefinedTermSet : SchemaCreativeWork, IDefinedTermSet {

    public new const string Type = "DefinedTermSet";

    [JsonProperty("hasDefinedTerm")]
    public SchemaList<SchemaDefinedTerm> HasDefinedTerms { get; set; } = [];

    public SchemaDefinedTermSet() : base(Type) { }

    public bool ShouldSerializeHasDefinedTerms() => ShouldSerialize(HasDefinedTerms);

    public static new SchemaDefinedTermSet Create() => new();

}