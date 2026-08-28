using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Sonora.Domain;

public static partial class TextNormalizer
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var text = value.Trim();
        text = BracketedSuffixRegex().Replace(text, string.Empty);
        text = FeaturedArtistRegex().Replace(text, string.Empty);
        text = RadioEditSuffixRegex().Replace(text, string.Empty);
        text = StripDiacritics(text);
        text = text.ToLowerInvariant();
        text = StripPunctuation(text);
        text = CollapsedWhitespaceRegex().Replace(text, " ").Trim();
        return text;
    }

    private static string StripDiacritics(string text)
    {
        var formD = text.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(ch);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    private static string StripPunctuation(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            if (char.IsLetterOrDigit(ch) || char.IsWhiteSpace(ch))
            {
                builder.Append(ch);
            }
        }

        return builder.ToString();
    }

    [GeneratedRegex(@"\s*[\(\[][^()\[\]]*[\)\]]", RegexOptions.CultureInvariant)]
    private static partial Regex BracketedSuffixRegex();

    [GeneratedRegex(@"\s+(?:feat\.?|ft\.?|featuring)\s+.+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex FeaturedArtistRegex();

    [GeneratedRegex(@"\s*[-–—]\s*radio\s+edit\b.*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex RadioEditSuffixRegex();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex CollapsedWhitespaceRegex();
}
