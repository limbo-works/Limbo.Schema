namespace Limbo.Schema.Models.Articles;

/// <summary>
/// A NewsArticle is an article whose content reports news,
/// or provides background context for understanding the news.
/// </summary>
/// <see href="https://schema.org/NewsArticle"/>
public class SchemaNewsArticle : SchemaArticle {

    public new const string Type = "NewsArticle";

    public SchemaNewsArticle() : base(Type) { }

    /// <summary>
    /// Initializes a new instance with the specified schema type.
    /// </summary>
    /// <remarks>Intended for use by derived types.</remarks>
    protected SchemaNewsArticle(string type) : base(type) { }

    public static new SchemaNewsArticle Create() {
        return new SchemaNewsArticle();
    }

}