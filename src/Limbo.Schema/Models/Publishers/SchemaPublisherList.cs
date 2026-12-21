using System.Collections.Generic;
using Limbo.Schema.Models.Organizations;

namespace Limbo.Schema.Models.Publishers;

/// <summary>
/// A list of publishers for the <c>publisher</c> property. A single publisher is written as a value rather than an
/// array.
/// </summary>
/// <see cref="IPublisher"/>
/// <see href="https://schema.org/publisher"/>
public class SchemaPublisherList : SchemaList<IPublisher> {

    public SchemaPublisherList() { }

    public SchemaPublisherList(IEnumerable<IPublisher> items) : base(items) { }

    public SchemaPublisherList(IPublisher item) {
        Add(item);
    }

    public static implicit operator SchemaPublisherList(SchemaOrganization item) => new(item);

    public static implicit operator SchemaPublisherList(SchemaReference item) => new(item);

}