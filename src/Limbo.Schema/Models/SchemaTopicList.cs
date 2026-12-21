using System.Collections.Generic;

namespace Limbo.Schema.Models;

/// <summary>
/// A list of topics as text, URLs or structured things, e.g. for <c>knowsAbout</c>. A single topic is written as a
/// value rather than an array.
/// </summary>
/// <see cref="ITopic"/>
/// <see href="https://schema.org/knowsAbout"/>
public class SchemaTopicList : SchemaList<ITopic> {

    public SchemaTopicList() { }

    public SchemaTopicList(IEnumerable<ITopic> items) : base(items) { }

    public void Add(string text) => base.Add(new SchemaText(text));

    public static implicit operator SchemaTopicList(string text) => new() { text };

    public static implicit operator SchemaTopicList(SchemaThing thing) => new() { thing };

}