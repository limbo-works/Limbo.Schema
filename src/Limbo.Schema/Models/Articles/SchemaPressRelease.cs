using Newtonsoft.Json;

namespace Limbo.Schema.Models.Articles;

public class SchemaPressRelease : SchemaNewsArticle {

    [JsonProperty("genre")]
    public string Genre => "Press release";

    public static new SchemaPressRelease Create() => new();

}