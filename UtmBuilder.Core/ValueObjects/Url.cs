using UtmBuilder.Core.ValueObjects.Exceptions;

namespace UtmBuilder.Core.ValueObjects;

public class Url : ValueObject
{
    public Url(string address)
    {
        Address = address;
        InvalidUrlException.ThrowIfInvalidUrl(address);
    }

    /// <summary>
    /// Address of URL (Website link)
    /// </summary>

    public string Address { get; }
}