using System.Globalization;
using System.Net.Mail;

namespace BankSystem.Services.Helpers;

public static class ValidationService
{
    public static bool IsCurrencyValid(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var trimmedValue = value.Trim();
        foreach (var culture in CultureInfo.GetCultures(CultureTypes.AllCultures))
        {
            if (string.IsNullOrEmpty(culture.Name))
            {
                continue;
            }

            try
            {
                var regionInfo = new RegionInfo(culture.Name);
                if (string.Equals(regionInfo.ISOCurrencySymbol, trimmedValue, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            catch (ArgumentException)
            {
            }
        }

        return false;
    }

    public static bool IsEmailValid(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        try
        {
            var mailAddress = new MailAddress(value.Trim());
            return mailAddress.Address == value.Trim();
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

