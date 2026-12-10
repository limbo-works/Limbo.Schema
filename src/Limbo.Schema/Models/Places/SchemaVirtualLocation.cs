namespace Limbo.Schema.Models.Places;

public class SchemaVirtualLocation : SchemaThing, ILocation {

    public new const string Type = "VirtualLocation";

    public SchemaVirtualLocation() : base(Type) { }

    public static SchemaVirtualLocation Create() => new();

}