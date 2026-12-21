using Limbo.Schema.Models.Addresses;
using Limbo.Schema.Models.Places;

namespace Limbo.Schema.Models;

/// <summary>
/// Interface describing a value for the <c>location</c> property: a physical place, a postal address or a virtual
/// location.
/// </summary>
/// <see cref="IPlace"/>
/// <see cref="SchemaPlace"/>
/// <see cref="SchemaPostalAddress"/>
/// <see cref="SchemaVirtualLocation"/>
/// <see href="https://schema.org/location"/>
public interface ILocation;