using System.Text.RegularExpressions;

namespace UtmBuilder.Core.ValueObjects.Exceptions;

public partial class InvalidUrlException(
    string message = InvalidUrlException.DefaultErrorMessage) : Exception(message)
{
    private const string DefaultErrorMessage = "Invalid url";

    public static void ThrowIfInvalidUrl(
        string address,
        string message = DefaultErrorMessage)
    {
        if (string.IsNullOrEmpty(address))
            throw new InvalidUrlException(message);

        if (!MyRegex().IsMatch(address))
            throw new InvalidUrlException(message);
    }

    [GeneratedRegex(
        @"^(http|https):(\/\/www\.|\/\/www\.|\/\/)[a-z0-9]+([\-\.]{1}[a-z0-9]+)*\.[a-z]{2,5}(:[0-9]{1,5})?(\/.*)?$|(http|https):(\/\/localhost:\d*|\/\/127\.([0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])\.([0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])\.([0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5]))(:[0-9]{1,5})?(\/.*)?$")]
    private static partial Regex MyRegex();
}