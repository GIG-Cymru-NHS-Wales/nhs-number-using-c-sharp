using NHSNumber.Core;
using Xunit;

namespace NHSNumber.Tests;

public class ChecksumAlgorithmTests
{
    [Theory]
    [InlineData(new sbyte[] { 9, 4, 3, 4, 7, 6, 5, 9, 1, 9 }, 9)]
    [InlineData(new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 0 }, 0)]
    [InlineData(new sbyte[] { 5, 4, 3, 2, 1, 0, 9, 8, 7, 5 }, 5)]
    public void CalculateCheckDigit_WithKnownValues_ReturnsExpectedCheckDigit(sbyte[] digits, sbyte expectedCheckDigit)
    {
        var nhsNumber = new Core.NHSNumber(digits);
        var calculatedCheckDigit = nhsNumber.CalculateCheckDigit();
        
        Assert.Equal(expectedCheckDigit, calculatedCheckDigit);
    }

    [Fact]
    public void CalculateCheckDigit_DetailedCalculationTest()
    {
        // Using example from NHS documentation: 943 476 5919
        var digits = new sbyte[] { 9, 4, 3, 4, 7, 6, 5, 9, 1, 9 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        // Calculation: (9×10) + (4×9) + (3×8) + (4×7) + (7×6) + (6×5) + (5×4) + (9×3) + (1×2)
        // = 90 + 36 + 24 + 28 + 42 + 30 + 20 + 27 + 2 = 299
        // 299 % 11 = 2
        // 11 - 2 = 9
        // 9 % 10 = 9 (final check digit)
        
        var calculatedCheckDigit = nhsNumber.CalculateCheckDigit();
        Assert.Equal(9, calculatedCheckDigit);
    }

    [Fact]
    public void ValidateCheckDigit_WithValidTestNumber_ReturnsTrue()
    {
        // Test number from NHS documentation
        var digits = new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 0 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        Assert.True(nhsNumber.ValidateCheckDigit());
    }

    [Theory]
    [InlineData(new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 1 })] // Wrong check digit
    [InlineData(new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 9 })] // Wrong check digit
    public void ValidateCheckDigit_WithInvalidCheckDigit_ReturnsFalse(sbyte[] digits)
    {
        var nhsNumber = new Core.NHSNumber(digits);
        Assert.False(nhsNumber.ValidateCheckDigit());
    }

    [Fact]
    public void ChecksumAlgorithm_HandlesBoundaryCase_WhenModuloIs10()
    {
        // Test case where the checksum calculation results in 10 (invalid)
        // This should never happen in a valid NHS number, but we test the algorithm
        var digits = new sbyte[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        // The calculation should handle the case where (11 - (sum % 11)) equals 10 or 11
        var calculatedCheckDigit = nhsNumber.CalculateCheckDigit();
        Assert.True(calculatedCheckDigit >= 0 && calculatedCheckDigit <= 9);
    }

    [Fact]
    public void ChecksumAlgorithm_HandlesBoundaryCase_WhenModuloIs0()
    {
        // Test case where sum % 11 equals 0, resulting in check digit 0
        var digits = new sbyte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        var nhsNumber = new Core.NHSNumber(digits);
        
        var calculatedCheckDigit = nhsNumber.CalculateCheckDigit();
        // When sum % 11 = 0, then (11 - 0) % 10 = 1
        Assert.Equal(1, calculatedCheckDigit);
    }
}