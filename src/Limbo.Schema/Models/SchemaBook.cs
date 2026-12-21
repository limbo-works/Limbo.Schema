using Newtonsoft.Json;

namespace Limbo.Schema.Models;

/// <summary>
/// A book.
/// </summary>
/// <see href="https://schema.org/Book"/>
public class SchemaBook : SchemaCreativeWork {

    public new const string Type = "Book";

    [JsonProperty("isbn", NullValueHandling = NullValueHandling.Ignore)]
    public string? Isbn { get; set; }

    public SchemaBook() : base(Type) { }

    public static new SchemaBook Create() => new();

}