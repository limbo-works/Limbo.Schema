namespace Limbo.Schema.Models.Places;

/// <summary>
/// Interface describing a place or a reference to one.
/// </summary>
/// <see cref="SchemaPlace"/>
/// <see cref="SchemaReference"/>
/// <see href="https://schema.org/Place"/>
public interface IPlace : IAreaServed, ILocation;