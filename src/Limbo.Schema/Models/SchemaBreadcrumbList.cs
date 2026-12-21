namespace Limbo.Schema.Models;

/// <summary>
/// A list of links that shows the position of the current page in the site hierarchy, typically ending with the current
/// page.
/// </summary>
/// <see href="https://schema.org/BreadcrumbList"/>
public class SchemaBreadcrumbList : SchemaItemList {

    public new const string Type = "BreadcrumbList";

    public SchemaBreadcrumbList() : base(Type) { }

    public static new SchemaBreadcrumbList Create() => new();

}