namespace Limbo.Schema.Models.Places;

/// <summary>
/// An online or virtual location for attending events, e.g. the URL of a live stream.
/// </summary>
/// <see href="https://schema.org/VirtualLocation"/>
public class SchemaVirtualLocation : SchemaThing, ILocation {

    public new const string Type = "VirtualLocation";

    public SchemaVirtualLocation() : base(Type) { }

    public static SchemaVirtualLocation Create() => new();

}