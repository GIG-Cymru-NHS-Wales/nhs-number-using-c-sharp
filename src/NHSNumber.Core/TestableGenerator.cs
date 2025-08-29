using System;

namespace NHSNumber.Core;

/// <summary>
/// Provides utilities for generating testable NHS Numbers that are valid but never issued.
/// These numbers are in the range 999 000 0000 to 999 999 9999.
/// </summary>
public static class TestableGenerator
{
    private static readonly Random _random = new();
    
    /// <summary>
    /// Gets the minimum testable NHS Number (999 000 0000).
    /// This number is valid but is guaranteed to never be issued.
    /// </summary>
    public static NHSNumber TestableMin { get; } = new(new sbyte[] { 9, 9, 9, 0, 0, 0, 0, 0, 0, 0 });

    /// <summary>
    /// Gets the maximum testable NHS Number (999 999 9999).
    /// This number is valid but is guaranteed to never be issued.
    /// </summary>
    public static NHSNumber TestableMax { get; } = new(new sbyte[] { 9, 9, 9, 9, 9, 9, 9, 9, 9, 9 });

    /// <summary>
    /// Generates a random testable NHS Number in the valid test range.
    /// The generated number is valid but is guaranteed to never be issued.
    /// </summary>
    /// <returns>A random testable NHS Number.</returns>
    public static NHSNumber GenerateTestableRandom()
    {
        var digits = new sbyte[10];
        digits[0] = 9; // First digit always 9
        digits[1] = 9; // Second digit always 9  
        digits[2] = 9; // Third digit always 9
        
        // Generate random digits for positions 3-9
        for (int i = 3; i < 10; i++)
        {
            digits[i] = (sbyte)_random.Next(0, 10);
        }
        
        return new NHSNumber(digits);
    }

    /// <summary>
    /// Checks if an NHS Number is in the testable range.
    /// </summary>
    /// <param name="nhsNumber">The NHS Number to check.</param>
    /// <returns>True if the number is in the testable range, false otherwise.</returns>
    public static bool IsInTestableRange(NHSNumber nhsNumber)
    {
        return nhsNumber >= TestableMin && nhsNumber <= TestableMax;
    }
}