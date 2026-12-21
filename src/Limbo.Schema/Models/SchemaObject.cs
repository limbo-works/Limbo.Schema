using System.Collections.Generic;

namespace Limbo.Schema.Models;

/// <summary>
/// Base class for schema objects, with helpers for leaving empty lists out of the JSON.
/// </summary>
/// <see href="https://schema.org/docs/datamodel.html"/>
public abstract class SchemaObject {

    protected static bool ShouldSerialize<T>(ICollection<T> collection) => collection.Count > 0;

}