namespace Limbo.Schema.Models;

/// <summary>
/// A website: a set of related web pages and other items, typically served from a single domain.
/// </summary>
/// <see href="https://schema.org/WebSite"/>
public class SchemaWebSite : SchemaCreativeWork {

    public new const string Type = "WebSite";

    public SchemaWebSite() : base(Type) { }

}