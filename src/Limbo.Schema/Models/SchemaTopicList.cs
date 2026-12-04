namespace Limbo.Schema.Models;

public class SchemaTopicList : SchemaList<ITopic> {

    public void Add(string text) => base.Add(new SchemaText(text));

    public static implicit operator SchemaTopicList(string text) =>
        new() { text };

    public static implicit operator SchemaTopicList(SchemaThing thing) =>
        new() { thing };

}