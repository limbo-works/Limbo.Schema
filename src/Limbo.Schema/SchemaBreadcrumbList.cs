namespace Limbo.Schema.Models;

public class SchemaBreadcrumbList : SchemaItemList {

    public new const string Type = "BreadcrumbList";

    public SchemaBreadcrumbList() : base(Type) { }

    public static new SchemaBreadcrumbList Create() => new();

}