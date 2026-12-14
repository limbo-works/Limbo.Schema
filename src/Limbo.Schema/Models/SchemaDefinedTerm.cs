namespace Limbo.Schema.Models;

/// <summary>A word, name, acronym, or phrase with a formal definition.</summary>
/// <see href="https://schema.org/DefinedTerm"/>
public class SchemaDefinedTerm : SchemaThing {

    public new const string Type = "DefinedTerm";

    public SchemaDefinedTerm() : base(Type) { }

}