namespace Limbo.Schema.Models.Articles;

/// <summary>
/// A scholarly article, such as a peer-reviewed journal article.
/// </summary>
/// <see href="https://schema.org/ScholarlyArticle"/>
public class SchemaScholarlyArticle : SchemaArticle {

    public new const string Type = "ScholarlyArticle";

    public SchemaScholarlyArticle() : base(Type) { }

    public static new SchemaScholarlyArticle Create() => new();

}