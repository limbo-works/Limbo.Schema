namespace Limbo.Schema.Models.Articles;

/// <summary>
/// An opinion piece in a news publication, such as an editorial, column or op-ed.
/// </summary>
/// <see href="https://schema.org/OpinionNewsArticle"/>
public class SchemaOpinionNewsArticle : SchemaNewsArticle {

    public new const string Type = "OpinionNewsArticle";

    public SchemaOpinionNewsArticle() : base(Type) { }

    public static new SchemaOpinionNewsArticle Create() {
        return new SchemaOpinionNewsArticle();
    }

}