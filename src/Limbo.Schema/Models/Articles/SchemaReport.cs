using Newtonsoft.Json;

namespace Limbo.Schema.Models.Articles;

public class SchemaReport : SchemaArticle {

    public new const string Type = "Report";

    [JsonProperty("reportNumber", NullValueHandling = NullValueHandling.Ignore)]
    public string? ReportNumber { get; set; }

    public SchemaReport() : base(Type) { }

    public static new SchemaReport Create() => new();

}