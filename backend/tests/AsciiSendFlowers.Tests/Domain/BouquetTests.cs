using AsciiSendFlowers.Domain.Entities;
using Xunit;

namespace AsciiSendFlowers.Tests.Domain;

public sealed class BouquetTests
{
    [Fact]
    public void CleanText_RemovesControlCharsCollapsesSpacesAndTrims()
    {
        var cleaned = Bouquet.CleanText("  Ana\u0007   María\t\n  ", Bouquet.MaxToLength);

        Assert.Equal("Ana María", cleaned);
    }

    [Fact]
    public void CleanText_TruncatesWithoutSplittingEmojiSurrogatePair()
    {
        var input = new string('a', 39) + "🌸";

        var cleaned = Bouquet.CleanText(input, Bouquet.MaxToLength);

        Assert.Equal(39, cleaned.Length);
        Assert.Equal(new string('a', 39), cleaned);
    }

    [Fact]
    public void Create_NormalizesFieldsAndEnforcesMaxLengths()
    {
        var longNote = new string('x', 160);

        var bouquet = Bouquet.Create("  K9X2M ", "  Ana   Luis ", " Diego ", longNote);

        Assert.Equal("k9x2m", bouquet.Code);
        Assert.Equal("Ana Luis", bouquet.To);
        Assert.Equal("Diego", bouquet.From);
        Assert.Equal(Bouquet.MaxNoteLength, bouquet.Note.Length);
        Assert.NotEqual(Guid.Empty, bouquet.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \n\t ")]
    public void Create_ThrowsWhenToIsEmpty(string invalidTo)
    {
        Assert.Throws<ArgumentException>(() => Bouquet.Create("abc234", invalidTo));
    }

    [Theory]
    [InlineData("")]
    [InlineData("abcd")]
    [InlineData("abc-234")]
    [InlineData("abcdefghijklm")]
    public void Create_ThrowsWhenCodeIsInvalid(string invalidCode)
    {
        Assert.Throws<ArgumentException>(() => Bouquet.Create(invalidCode, "Ana"));
    }
}
