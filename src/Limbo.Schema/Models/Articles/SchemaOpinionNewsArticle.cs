namespace Limbo.Schema.Models.Articles;

public class SchemaOpinionNewsArticle : SchemaNewsArticle {

    public new const string Type = "OpinionNewsArticle";

    public SchemaOpinionNewsArticle() : base(Type) { }

    public static new SchemaOpinionNewsArticle Create() => new();

}