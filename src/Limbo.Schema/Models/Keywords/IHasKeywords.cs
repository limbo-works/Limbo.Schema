using Newtonsoft.Json;

namespace Limbo.Schema.Models.Keywords;

/// <summary>
/// Interface for types with a <c>keywords</c> property.
/// </summary>
/// <see cref="SchemaKeywordList"/>
/// <see href="https://schema.org/keywords"/>
public interface IHasKeywords {

    [JsonProperty("keywords")]
    SchemaKeywordList Keywords { get; set; }

}