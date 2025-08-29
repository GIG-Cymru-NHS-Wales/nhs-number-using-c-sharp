using System;
using System.Linq;
using System.Text.Json.Serialization;

namespace NHSNumber.Core;

/// <summary>
/// NHS Number is a unique identifier for patients in the National Health
/// Service of England, Wales, and the Isle of Man.
/// 
/// References:
/// * <see href="https://en.wikipedia.org/wiki/National_Health_Service">National Health Service (NHS)</see>
/// * <see href="https://en.wikipedia.org/wiki/NHS_number">NHS Number</see>
/// </summary>
public readonly struct NHSNumber : IEquatable<NHSNumber>, IComparable<NHSNumber>
{
    private readonly sbyte[] _digits;

    /// <summary>
    /// Gets the 10 digits that make up the NHS Number.
    /// </summary>
    public ReadOnlySpan<sbyte> Digits => _digits ?? new sbyte[10];

    /// <summary>
    /// Creates a new NHS Number instance with the provided digits.
    /// </summary>
    /// <param name="digits">Array of 10 digits (0-9) representing the NHS Number.</param>
    /// <exception cref="ArgumentException">Thrown when the digits array is not exactly 10 elements or contains invalid values.</exception>
    public NHSNumber(sbyte[] digits)
    {
        if (digits?.Length != 10)
            throw new ArgumentException("NHS Number must have exactly 10 digits.", nameof(digits));
        
        if (digits.Any(d => d < 0 || d > 9))
            throw new ArgumentException("All digits must be between 0 and 9.", nameof(digits));

        _digits = new sbyte[10];
        Array.Copy(digits, _digits, 10);
    }

    /// <summary>
    /// Gets the NHS Number check digit (the last digit).
    /// </summary>
    /// <returns>The check digit.</returns>
    public sbyte GetCheckDigit() => Digits[9];

    /// <summary>
    /// Calculates the NHS Number check digit using the checksum algorithm.
    /// </summary>
    /// <returns>The calculated check digit.</returns>
    public sbyte CalculateCheckDigit()
    {
        var digits = Digits;
        var sum = 0;
        for (int i = 0; i < 9; i++)
        {
            sum += digits[i] * (10 - i);
        }

        return (sbyte)((11 - (sum % 11)) % 10);
    }

    /// <summary>
    /// Validates that the NHS Number check digit equals the calculated check digit.
    /// </summary>
    /// <returns>True if the check digit is valid, false otherwise.</returns>
    public bool ValidateCheckDigit() => GetCheckDigit() == CalculateCheckDigit();

    /// <summary>
    /// Formats the NHS Number as a 10-digit number with spaces in "XXX XXX XXXX" format.
    /// </summary>
    /// <returns>A formatted string representation of the NHS Number.</returns>
    public override string ToString()
    {
        var digits = Digits;
        return $"{digits[0]}{digits[1]}{digits[2]} {digits[3]}{digits[4]}{digits[5]} {digits[6]}{digits[7]}{digits[8]}{digits[9]}";
    }

    /// <summary>
    /// Parses a string representation of an NHS Number.
    /// </summary>
    /// <param name="value">The string to parse. Can be 10 digits or in "XXX XXX XXXX" format.</param>
    /// <returns>A parsed NHS Number.</returns>
    /// <exception cref="ArgumentException">Thrown when the string format is invalid.</exception>
    public static NHSNumber Parse(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(value));

        if (value.Length == 10)
        {
            return ParseDigitsOnly(value);
        }
        else if (value.Length == 12)
        {
            return ParseWithSpaces(value);
        }
        else
        {
            throw new ArgumentException("Invalid NHS Number format. Expected 10 digits or 'XXX XXX XXXX' format.", nameof(value));
        }
    }

    /// <summary>
    /// Tries to parse a string representation of an NHS Number.
    /// </summary>
    /// <param name="value">The string to parse.</param>
    /// <param name="nhsNumber">The parsed NHS Number if successful.</param>
    /// <returns>True if parsing was successful, false otherwise.</returns>
    public static bool TryParse(string value, out NHSNumber nhsNumber)
    {
        try
        {
            nhsNumber = Parse(value);
            return true;
        }
        catch
        {
            nhsNumber = default;
            return false;
        }
    }

    private static NHSNumber ParseDigitsOnly(string value)
    {
        var digits = new sbyte[10];
        for (int i = 0; i < 10; i++)
        {
            if (!char.IsDigit(value[i]))
                throw new ArgumentException($"Invalid character '{value[i]}' at position {i}.", nameof(value));
            
            digits[i] = (sbyte)(value[i] - '0');
        }
        return new NHSNumber(digits);
    }

    private static NHSNumber ParseWithSpaces(string value)
    {
        if (value[3] != ' ' || value[7] != ' ')
            throw new ArgumentException("Spaces must be at positions 3 and 7 for 'XXX XXX XXXX' format.", nameof(value));

        var digits = new sbyte[10];
        var positions = new[] { 0, 1, 2, 4, 5, 6, 8, 9, 10, 11 };
        
        for (int i = 0; i < 10; i++)
        {
            var pos = positions[i];
            if (!char.IsDigit(value[pos]))
                throw new ArgumentException($"Invalid character '{value[pos]}' at position {pos}.", nameof(value));
            
            digits[i] = (sbyte)(value[pos] - '0');
        }
        
        return new NHSNumber(digits);
    }

    public bool Equals(NHSNumber other)
    {
        return _digits != null && other._digits != null && _digits.SequenceEqual(other._digits);
    }

    public override bool Equals(object? obj)
    {
        return obj is NHSNumber other && Equals(other);
    }

    public override int GetHashCode()
    {
        if (_digits == null) return 0;
        
        var hash = new HashCode();
        foreach (var digit in _digits)
        {
            hash.Add(digit);
        }
        return hash.ToHashCode();
    }

    public int CompareTo(NHSNumber other)
    {
        if (_digits == null && other._digits == null) return 0;
        if (_digits == null) return -1;
        if (other._digits == null) return 1;

        for (int i = 0; i < 10; i++)
        {
            var comparison = _digits[i].CompareTo(other._digits[i]);
            if (comparison != 0) return comparison;
        }
        return 0;
    }

    public static bool operator ==(NHSNumber left, NHSNumber right) => left.Equals(right);
    public static bool operator !=(NHSNumber left, NHSNumber right) => !left.Equals(right);
    public static bool operator <(NHSNumber left, NHSNumber right) => left.CompareTo(right) < 0;
    public static bool operator <=(NHSNumber left, NHSNumber right) => left.CompareTo(right) <= 0;
    public static bool operator >(NHSNumber left, NHSNumber right) => left.CompareTo(right) > 0;
    public static bool operator >=(NHSNumber left, NHSNumber right) => left.CompareTo(right) >= 0;

    public static implicit operator string(NHSNumber nhsNumber) => nhsNumber.ToString();
}