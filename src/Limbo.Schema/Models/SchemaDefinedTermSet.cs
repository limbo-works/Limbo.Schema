using Newtonsoft.Json;

namespace Limbo.Schema.Models;

public class SchemaDefinedTermSet : SchemaCreativeWork, IDefinedTermSet {

    public new const string Type = "DefinedTermSet";

    [JsonProperty("hasDefinedTerm")]
    public SchemaList<SchemaDefinedTerm> HasDefinedTerms { get; set; } = [];

    public SchemaDefinedTermSet() : base(Type) { }

    public bool ShouldSerializeHasDefinedTerms() => ShouldSerialize(HasDefinedTerms);

    public static new SchemaDefinedTermSet Create() => new();

}