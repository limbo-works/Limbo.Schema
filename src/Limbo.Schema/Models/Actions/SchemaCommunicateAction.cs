namespace Limbo.Schema.Models.Actions;

/// <summary>
/// The act of conveying information to another person, e.g. through a contact form.
/// </summary>
/// <see href="https://schema.org/CommunicateAction"/>
public class SchemaCommunicateAction : SchemaAction {

    public new const string Type = "CommunicateAction";

    public SchemaCommunicateAction() : base(Type) { }

    public static SchemaCommunicateAction Create(ITarget? target = null) => new() { Target = target };

}
