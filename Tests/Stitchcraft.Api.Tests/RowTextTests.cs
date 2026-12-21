using Xunit;
using Stitchcraft.Api.Helpers;

namespace Stitchcraft.Api.Tests;

// ---------- ROW TEXT ----------
// Checks that pasted pattern text is read the way the form says it is

public class RowTextTests
{
    // ---------- HEADINGS ----------

    [Fact]
    public void A_line_starting_with_hash_is_a_heading()
    {
        Assert.True(RowText.IsHeading("# Head"));
        Assert.False(RowText.IsHeading("Magic ring, 6 sc (6)"));
    }

    [Fact]
    public void Heading_title_drops_the_hash_and_the_repeat()
    {
        Assert.Equal("Sleeves", RowText.HeadingTitle("# Sleeves x2"));
    }

    // A section without x2 is made once, x200 is capped at 20
    [Theory]
    [InlineData("# Sleeves x2", 2)]
    [InlineData("# Body", 1)]
    [InlineData("# Too many x200", 20)]
    public void Repeat_count_comes_from_xN(string line, int expected)
    {
        Assert.Equal(expected, RowText.RepeatCount(line));
    }

    // ---------- ROW RANGES ----------

    // Rows 4-46 is 43 rows to tick, a normal line is just one
    [Theory]
    [InlineData("Rows 4-46: sc around", 43)]
    [InlineData("Rnd 3-5: dc around", 3)]
    [InlineData("Magic ring, 6 sc (6)", 1)]
    public void Row_count_comes_from_the_range(string line, int expected)
    {
        Assert.Equal(expected, RowText.RowCount(line));
    }

    // ---------- CLEANING ----------

    // The row number is removed, but everything after it stays
    [Theory]
    [InlineData("Rnd 3: sc around", "sc around")]
    [InlineData("Round 2: 2 dc in each", "2 dc in each")]
    [InlineData("Row 1: magic ring", "magic ring")]
    public void Single_row_prefix_is_removed(string line, string expected)
    {
        Assert.Equal(expected, RowText.Clean(line));
    }

    // Ranges and headings are kept as written, so they still work later
    [Theory]
    [InlineData("Rows 4-46: sc around")]
    [InlineData("# Head")]
    public void Ranges_and_headings_are_kept(string line)
    {
        Assert.Equal(line, RowText.Clean(line));
    }
}
