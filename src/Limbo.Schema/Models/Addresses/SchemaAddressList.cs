using System.Collections.Generic;

namespace Limbo.Schema.Models.Addresses;

/// <summary>
/// A list of addresses for the <c>address</c> property. A single address is written as a value rather than an array.
/// </summary>
/// <see cref="IAddress"/>
/// <see href="https://schema.org/address"/>
public class SchemaAddressList : SchemaList<IAddress> {

    public SchemaAddressList() { }

    public SchemaAddressList(IEnumerable<IAddress> items) : base(items) { }

    public SchemaAddressList(IAddress item) {
        Add(item);
    }

    public static implicit operator SchemaAddressList(SchemaPostalAddress item) => new(item);

    public static implicit operator SchemaAddressList(SchemaText item) => new(item);

}