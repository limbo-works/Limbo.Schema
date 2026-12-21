using System.Collections.Generic;

namespace Limbo.Schema.Models.People;

/// <summary>
/// A list of people.
/// </summary>
/// <see cref="SchemaPerson"/>
/// <see href="https://schema.org/Person"/>
public class SchemaPersonList : List<SchemaPerson>;