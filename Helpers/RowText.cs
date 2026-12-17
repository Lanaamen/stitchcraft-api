using System.Text.RegularExpressions;

namespace Stitchcraft.Api.Helpers;

// A row that starts with # is a section heading, like "# Sleeves x2",
// it's shown as a subheading and never gets a checkbox
public static class RowText
{
    // "x2" or "X3" at the very end of a heading
    private static readonly Regex RepeatPattern = new(@"\s+x(\d+)\s*$", RegexOptions.IgnoreCase);

    public static bool IsHeading(string instruction) =>
        instruction.TrimStart().StartsWith('#');

    // "# Sleeves x2" → "Sleeves"
    public static string HeadingTitle(string instruction)
    {
        var text = instruction.TrimStart().TrimStart('#').Trim();
        return RepeatPattern.Replace(text, "").Trim();
    }

    // "# Sleeves x2" → 2, "# Body" → 1. Capped at 20 so a typo like
    // "x200" doesn't create thousands of checkboxes
    public static int RepeatCount(string instruction)
    {
        var match = RepeatPattern.Match(instruction);
        if (!match.Success) return 1;
        return Math.Clamp(int.Parse(match.Groups[1].Value), 1, 20);
    }
}
