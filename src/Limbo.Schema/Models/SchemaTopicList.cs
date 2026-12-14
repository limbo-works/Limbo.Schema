using System.Collections.Generic;

namespace Limbo.Schema.Models;

/// <summary>Topics represented as text, URLs, or structured things.</summary>
public class SchemaTopicList : SchemaList<ITopic> {

    public SchemaTopicList() { }

    public SchemaTopicList(IEnumerable<ITopic> items) : base(items) { }

    public void Add(string text) => base.Add(new SchemaText(text));

    public static implicit operator SchemaTopicList(string text) => new() { text };

    public static implicit operator SchemaTopicList(SchemaThing thing) => new() { thing };

}