using Sonora.Domain;
using Xunit;

namespace Sonora.Application.Tests;

public sealed class TextNormalizerTests
{
    [Theory]
    [InlineData("Helplessness Blues (Remastered 2011)", "helplessness blues")]
    [InlineData("Blinding Lights - Radio Edit", "blinding lights")]
    [InlineData("Get Lucky (feat. Pharrell Williams) - Radio Edit", "get lucky")]
    [InlineData("SICKO MODE (feat. Drake)", "sicko mode")]
    [InlineData("Old Town Road ft. Billy Ray Cyrus", "old town road")]
    [InlineData("One Dance featuring Wizkid & Kyla", "one dance")]
    [InlineData("Café Del Mar", "cafe del mar")]
    [InlineData("Señorita", "senorita")]
    [InlineData("Naïve", "naive")]
    [InlineData("Überlin", "uberlin")]
    [InlineData("Don't Stop Believin'", "dont stop believin")]
    [InlineData("Mr. Brightside", "mr brightside")]
    [InlineData("HUMBLE.", "humble")]
    [InlineData("7 rings", "7 rings")]
    [InlineData("Smells Like Teen Spirit [Deluxe Edition]", "smells like teen spirit")]
    [InlineData("Bohemian Rhapsody (Live at Wembley)", "bohemian rhapsody")]
    [InlineData("  Too   much   space  ", "too much space")]
    [InlineData("Nikes", "nikes")]
    public void Normalize_real_world_titles(string input, string expected)
    {
        Assert.Equal(expected, TextNormalizer.Normalize(input));
    }

    [Fact]
    public void Normalize_null_or_whitespace_is_empty()
    {
        Assert.Equal(string.Empty, TextNormalizer.Normalize(null));
        Assert.Equal(string.Empty, TextNormalizer.Normalize("   "));
    }
}
