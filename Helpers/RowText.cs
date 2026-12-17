using System.Text.RegularExpressions;

namespace Stitchcraft.Api.Helpers;

// Everything about reading a row's text lives here, so the rules are the same
// everywhere: headings ("# Sleeves x2"), row prefixes ("Rnd 3:") and ranges ("Rows 4-46:")
public static class RowText
{
    // "x2" at the end of a heading
    private static readonly Regex SectionRepeat = new(@"\s+x(\d+)\s*$", RegexOptions.IgnoreCase);

    // "Row 3:", "Rnd 3.", "R3)", "Rows 4-46:", "Rounds 4–46" at the start of a row
    private static readonly Regex RowPrefix = new(
        @"^\s*(?:rows?|rnds?|rounds?|r)\.?\s*(\d+)(?:\s*[-–—]\s*(\d+))?\s*[:.)]?\s*(.+)$",
        RegexOptions.IgnoreCase);

    // ---------- HEADINGS ----------

    public static bool IsHeading(string instruction) =>
        instruction.TrimStart().StartsWith('#');

    // "# Sleeves x2" into "Sleeves"
    public static string HeadingTitle(string instruction)
    {
        var text = instruction.TrimStart().TrimStart('#').Trim();
        return SectionRepeat.Replace(text, "").Trim();
    }

    // "# Sleeves x2" → 2, "# Body" → 1. Capped at 20 so a typo doesn't make thousands of boxes
    public static int RepeatCount(string instruction)
    {
        var match = SectionRepeat.Match(instruction);
        if (!match.Success) return 1;
        return Math.Clamp(int.Parse(match.Groups[1].Value), 1, 20);
    }

    // ---------- ROWS ----------

    // "Rows 4-46: sc around" → 43 rounds, "Rnd 3: 2 sc" → 1.
    // Capped at 200 so "Rows 1-9999" can't create thousands of checkboxes.
    public static int RowCount(string instruction)
    {
        var match = RowPrefix.Match(instruction);
        if (!match.Success || !match.Groups[2].Success) return 1;

        var from = int.Parse(match.Groups[1].Value);
        var to = int.Parse(match.Groups[2].Value);
        return to > from ? Math.Clamp(to - from + 1, 1, 200) : 1;
    }

    // The instruction without "Row 3:" / "Rows 4-46:" in front – the app numbers rows itself
    public static string WithoutPrefix(string instruction)
    {
        var match = RowPrefix.Match(instruction);
        return match.Success ? match.Groups[3].Value.Trim() : instruction.Trim();
    }

    // How a row is saved: a single "Rnd 3:" prefix is dropped,
    // but a range stays, since "Rows 4-46" tells us how many rounds it is
    public static string Clean(string instruction)
    {
        var text = instruction.Trim();
        if (IsHeading(text)) return text;
        return RowCount(text) > 1 ? text : WithoutPrefix(text);
    }
}
