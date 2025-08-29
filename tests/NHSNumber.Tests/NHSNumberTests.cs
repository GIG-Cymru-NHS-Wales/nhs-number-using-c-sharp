using NHSNumber.Core;
using Xunit;

namespace NHSNumber.Tests;

public class NHSNumberTests
{
    [Fact]
    public void New_WithValidDigits_CreatesNHSNumber()
    {
        var digits = new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        Assert.Equal("012 345 6789", nhsNumber.ToString());
    }

    [Fact]
    public void New_WithNullDigits_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Core.NHSNumber(null!));
    }

    [Fact]
    public void New_WithWrongNumberOfDigits_ThrowsArgumentException()
    {
        var digits = new sbyte[] { 0, 1, 2 };
        Assert.Throws<ArgumentException>(() => new Core.NHSNumber(digits));
    }

    [Fact]
    public void New_WithInvalidDigits_ThrowsArgumentException()
    {
        var digits = new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 10 };
        Assert.Throws<ArgumentException>(() => new Core.NHSNumber(digits));
    }

    [Fact]
    public void ToString_FormatsWithSpaces()
    {
        var digits = new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        Assert.Equal("012 345 6789", nhsNumber.ToString());
    }

    [Fact]
    public void GetCheckDigit_ReturnsLastDigit()
    {
        var digits = new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        Assert.Equal(9, nhsNumber.GetCheckDigit());
    }

    [Fact]
    public void CalculateCheckDigit_WithTestNumber_ReturnsCorrectCheckDigit()
    {
        var digits = new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 0 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        Assert.Equal(0, nhsNumber.CalculateCheckDigit());
    }

    [Fact]
    public void ValidateCheckDigit_WithValidNumber_ReturnsTrue()
    {
        var digits = new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 0 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        Assert.True(nhsNumber.ValidateCheckDigit());
    }

    [Fact]
    public void ValidateCheckDigit_WithInvalidNumber_ReturnsFalse()
    {
        var digits = new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 1 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        Assert.False(nhsNumber.ValidateCheckDigit());
    }

    [Fact]
    public void Equals_WithSameDigits_ReturnsTrue()
    {
        var digits = new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var nhsNumber1 = new Core.NHSNumber(digits);
        var nhsNumber2 = new Core.NHSNumber(digits);
        
        Assert.True(nhsNumber1.Equals(nhsNumber2));
        Assert.True(nhsNumber1 == nhsNumber2);
    }

    [Fact]
    public void Equals_WithDifferentDigits_ReturnsFalse()
    {
        var digits1 = new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var digits2 = new sbyte[] { 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 };
        var nhsNumber1 = new Core.NHSNumber(digits1);
        var nhsNumber2 = new Core.NHSNumber(digits2);
        
        Assert.False(nhsNumber1.Equals(nhsNumber2));
        Assert.True(nhsNumber1 != nhsNumber2);
    }

    [Fact]
    public void CompareTo_WorksCorrectly()
    {
        var smaller = new Core.NHSNumber(new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 });
        var larger = new Core.NHSNumber(new sbyte[] { 9, 8, 7, 6, 5, 4, 3, 2, 1, 0 });
        
        Assert.True(smaller < larger);
        Assert.True(larger > smaller);
        Assert.True(smaller <= larger);
        Assert.True(larger >= smaller);
    }

    [Fact]
    public void ImplicitStringConversion_WorksCorrectly()
    {
        var digits = new sbyte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        string nhsNumberString = nhsNumber;
        Assert.Equal("012 345 6789", nhsNumberString);
    }
}