using Limbo.Schema.Models.Organizations;
using Limbo.Schema.Models.People;

namespace Limbo.Schema.Models.Authors;

/// <summary>
/// Interface describing an author or a reference to an author: a person, an organization or a reference to one of them.
/// </summary>
/// <see cref="IOrganization"/>
/// <see cref="SchemaOrganization"/>
/// <see cref="SchemaPerson"/>
/// <see cref="SchemaReference"/>
/// <see href="https://schema.org/author"/>
public interface IAuthor;