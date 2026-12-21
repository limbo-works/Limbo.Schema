using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>A word, name, acronym, or phrase with a formal definition.</summary>
/// <see href="https://schema.org/DefinedTerm"/>
public class SchemaDefinedTerm : SchemaThing {

    public new const string Type = "DefinedTerm";

    /// <summary>
    /// A code that identifies the term within its <see cref="InDefinedTermSet"/>.
    /// </summary>
    /// <see href="https://schema.org/termCode"/>
    [JsonProperty("termCode", NullValueHandling = NullValueHandling.Ignore)]
    public string? TermCode { get; set; }

    /// <summary>
    /// The set the term belongs to: a <see cref="SchemaDefinedTermSet"/>, a reference to one, or its URL.
    /// </summary>
    /// <see href="https://schema.org/inDefinedTermSet"/>
    [JsonProperty("inDefinedTermSet", NullValueHandling = NullValueHandling.Ignore)]
    public IDefinedTermSet? InDefinedTermSet { get; set; }

    public SchemaDefinedTerm() : base(Type) { }

    public static SchemaDefinedTerm Create() => new();

}
