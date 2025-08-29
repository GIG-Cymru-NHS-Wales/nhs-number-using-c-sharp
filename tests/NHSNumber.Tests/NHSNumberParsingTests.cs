using NHSNumber.Core;
using Xunit;

namespace NHSNumber.Tests;

public class NHSNumberParsingTests
{
    [Fact]
    public void Parse_WithTenDigitsWithoutSpaces_ParsesCorrectly()
    {
        var input = "0123456789";
        var nhsNumber = Core.NHSNumber.Parse(input);
        var expected = new Core.NHSNumber(new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
        
        Assert.Equal(expected, nhsNumber);
    }

    [Fact]
    public void Parse_WithTwelveCharactersWithSpaces_ParsesCorrectly()
    {
        var input = "012 345 6789";
        var nhsNumber = Core.NHSNumber.Parse(input);
        var expected = new Core.NHSNumber(new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
        
        Assert.Equal(expected, nhsNumber);
    }

    [Fact]
    public void Parse_WithInvalidCharacters_ThrowsArgumentException()
    {
        var input = "012-345-6789";
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(input));
    }

    [Fact]
    public void Parse_WithLeadingSpace_ThrowsArgumentException()
    {
        var input = " 012 345 6789";
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(input));
    }

    [Fact]
    public void Parse_WithFirstSpaceButNotSecond_ThrowsArgumentException()
    {
        var input = "012 3456789";
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(input));
    }

    [Fact]
    public void Parse_WithSecondSpaceButNotFirst_ThrowsArgumentException()
    {
        var input = "012345 6789";
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(input));
    }

    [Fact]
    public void Parse_WithDoubleSpaces_ThrowsArgumentException()
    {
        var input = "012  345  6789";
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(input));
    }

    [Fact]
    public void Parse_WithTrailingSpace_ThrowsArgumentException()
    {
        var input = "012 345 6789 ";
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(input));
    }

    [Fact]
    public void Parse_WithWrongLength_ThrowsArgumentException()
    {
        var input = "012";
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(input));
    }

    [Fact]
    public void Parse_WithNullOrWhitespace_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(null!));
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse(""));
        Assert.Throws<ArgumentException>(() => Core.NHSNumber.Parse("   "));
    }

    [Fact]
    public void TryParse_WithValidInput_ReturnsTrue()
    {
        var input = "012 345 6789";
        var success = Core.NHSNumber.TryParse(input, out var nhsNumber);
        var expected = new Core.NHSNumber(new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
        
        Assert.True(success);
        Assert.Equal(expected, nhsNumber);
    }

    [Fact]
    public void TryParse_WithInvalidInput_ReturnsFalse()
    {
        var input = "invalid";
        var success = Core.NHSNumber.TryParse(input, out var nhsNumber);
        
        Assert.False(success);
    }
}