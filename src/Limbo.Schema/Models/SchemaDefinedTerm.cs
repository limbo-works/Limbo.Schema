using Limbo.Schema.Models.Keywords;
using Newtonsoft.Json;

namespace Limbo.Schema.Models;

public class SchemaDefinedTerm : SchemaThing, IKeyword {

    public new const string Type = "DefinedTerm";

    [JsonProperty("termCode", NullValueHandling = NullValueHandling.Ignore)]
    public string? TermCode { get; set; }

    [JsonProperty("inDefinedTermSet", NullValueHandling = NullValueHandling.Ignore)]
    public IDefinedTermSet? InDefinedTermSet { get; set; }

    public SchemaDefinedTerm() : base(Type) { }

}