using Newtonsoft.Json;

namespace Limbo.Schema.Models;

public class SchemaBook : SchemaCreativeWork {

    public new const string Type = "Book";

    [JsonProperty("isbn", NullValueHandling = NullValueHandling.Ignore)]
    public string? Isbn { get; set; }

    public SchemaBook() : base(Type) { }

    public static new SchemaBook Create() => new();

}