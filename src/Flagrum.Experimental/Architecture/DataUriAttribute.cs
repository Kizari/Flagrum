using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Flagrum.Experimental.Architecture;

public class DataUriAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        var text = value as string;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        text = text.Trim();

        return Regex.IsMatch(text,
            @"^data:\/\/(([aA-zZ]|[0-9]|_)+?\/)+?([aA-zZ]|[0-9]|_)+?(\.([aA-zZ]|[0-9]|_)+){1,2}$");
    }
}