using System.Text.RegularExpressions;

namespace KYC.Common.Validation;

public static partial class SsnValidator
{

    [GeneratedRegex(@"^[0-9]{8}-[0-9]{4}$")]
    private static partial Regex SwedishSsnRegex { get; }

    public static bool TryValidate(string? ssn, out string safeSsn)
    {
        safeSsn = string.Empty;

        if (string.IsNullOrWhiteSpace(ssn))
        {
            return false;
        }

        ssn = ssn.Trim();

        var isValid = SwedishSsnRegex.IsMatch(ssn);

        if (!isValid)
        {
            return false;
        }

        safeSsn = Uri.EscapeDataString(ssn);
        return true;
    }
}