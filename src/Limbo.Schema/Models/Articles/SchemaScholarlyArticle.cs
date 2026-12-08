namespace Limbo.Schema.Models.Articles;

public class SchemaScholarlyArticle : SchemaArticle {

    public new const string Type = "ScholarlyArticle";

    public SchemaScholarlyArticle() : base(Type) { }

    public static new SchemaScholarlyArticle Create() => new();

}