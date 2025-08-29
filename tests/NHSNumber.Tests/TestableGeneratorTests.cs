using NHSNumber.Core;
using Xunit;

namespace NHSNumber.Tests;

public class TestableGeneratorTests
{
    [Fact]
    public void TestableMin_HasCorrectValue()
    {
        var expected = new Core.NHSNumber(new sbyte[] { 9, 9, 9, 0, 0, 0, 0, 0, 0, 0 });
        Assert.Equal(expected, TestableGenerator.TestableMin);
    }

    [Fact]
    public void TestableMax_HasCorrectValue()
    {
        var expected = new Core.NHSNumber(new sbyte[] { 9, 9, 9, 9, 9, 9, 9, 9, 9, 9 });
        Assert.Equal(expected, TestableGenerator.TestableMax);
    }

    [Fact]
    public void GenerateTestableRandom_ReturnsValueInTestableRange()
    {
        var sample = TestableGenerator.GenerateTestableRandom();
        
        Assert.True(sample >= TestableGenerator.TestableMin);
        Assert.True(sample <= TestableGenerator.TestableMax);
        Assert.True(TestableGenerator.IsInTestableRange(sample));
    }

    [Fact]
    public void GenerateTestableRandom_GeneratesRandomValues()
    {
        var samples = new List<Core.NHSNumber>();
        for (int i = 0; i < 100; i++)
        {
            samples.Add(TestableGenerator.GenerateTestableRandom());
        }
        
        var uniqueSamples = samples.Distinct().Count();
        Assert.True(uniqueSamples > 50, "Should generate reasonably diverse random values");
    }

    [Fact]
    public void IsInTestableRange_WithTestableNumber_ReturnsTrue()
    {
        var testableNumber = new Core.NHSNumber(new sbyte[] { 9, 9, 9, 1, 2, 3, 4, 5, 6, 0 });
        Assert.True(TestableGenerator.IsInTestableRange(testableNumber));
    }

    [Fact]
    public void IsInTestableRange_WithNonTestableNumber_ReturnsFalse()
    {
        var nonTestableNumber = new Core.NHSNumber(new sbyte[] { 4, 0, 0, 1, 2, 3, 4, 5, 6, 7 });
        Assert.False(TestableGenerator.IsInTestableRange(nonTestableNumber));
    }

    [Fact]
    public void IsInTestableRange_WithBoundaryValues_ReturnsCorrectResult()
    {
        Assert.True(TestableGenerator.IsInTestableRange(TestableGenerator.TestableMin));
        Assert.True(TestableGenerator.IsInTestableRange(TestableGenerator.TestableMax));
    }
}