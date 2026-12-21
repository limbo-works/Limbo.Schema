using System.Collections.Generic;

namespace Limbo.Schema.Models;

/// <summary>
/// A list of identifiers for the <c>identifier</c> property. A single identifier is written as a value rather than an
/// array.
/// </summary>
/// <see cref="SchemaIdentifier"/>
/// <see href="https://schema.org/identifier"/>
public class SchemaIdentifierList : SchemaList<SchemaIdentifier> {

    public SchemaIdentifierList() { }

    public SchemaIdentifierList(IEnumerable<SchemaIdentifier> items) : base(items) { }

    public SchemaIdentifierList(SchemaIdentifier item) {
        Add(item);
    }

    public static implicit operator SchemaIdentifierList(SchemaIdentifier item) => new(item);

}