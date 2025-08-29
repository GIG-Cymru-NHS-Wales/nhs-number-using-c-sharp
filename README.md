# NHS Number (C#)

A C# implementation for validating and working with NHS Numbers, converted from the original Rust implementation.

## Overview

A National Health Service (NHS) Number is a unique identifier for patients in the National Health Service of England, Wales, and the Isle of Man. This library provides utilities for:

- Parsing NHS Numbers from strings
- Validating NHS Numbers using the official checksum algorithm
- Formatting NHS Numbers in the standard format
- Generating test numbers for development purposes

## Features

- **Full NHS Number validation** using the official modulus 11 checksum algorithm
- **Multiple input formats** supported: 10 digits (`1234567890`) or formatted (`123 456 7890`)
- **Type-safe implementation** using readonly struct with proper value semantics
- **Comprehensive test suite** with 41+ tests covering edge cases
- **Testable number generation** for development and testing (999 xxx xxxx range)
- **Clean Architecture** following SOLID principles and C# best practices

## Usage

```csharp
using NHSNumber.Core;

// Parse from string
var nhsNumber = NHSNumber.Parse("999 123 4560");

// Validate check digit
bool isValid = nhsNumber.ValidateCheckDigit();

// Format as string
string formatted = nhsNumber.ToString(); // "999 123 4560"

// Generate test numbers
var testNumber = TestableGenerator.GenerateTestableRandom();
```

## NHS Number Format

The NHS Number uses a 10-digit format in '3 3 4' layout:
- **Positions 1-9**: Identity digits
- **Position 10**: Check digit calculated using modulus 11 algorithm

### Valid Ranges
- **300 000 000 to 399 999 999** (England)
- **400 000 000 to 499 999 999** (England, Wales, Isle of Man)  
- **600 000 000 to 799 999 999** (England, Wales, Isle of Man)

### Test Range
- **999 000 0000 to 999 999 9999** (Valid format but never issued - safe for testing)

## Checksum Algorithm

The check digit is calculated by:
1. Multiplying each of the first 9 digits by (11 - position)
2. Summing all products
3. Taking modulus 11 of the sum
4. Subtracting from 11 and taking modulus 10

Example with `943 476 5919`:
- (9×10) + (4×9) + (3×8) + (4×7) + (7×6) + (6×5) + (5×4) + (9×3) + (1×2) = 299
- 299 % 11 = 2
- (11 - 2) % 10 = 9 ✓

## Building and Testing

```bash
# Build the solution
dotnet build NHSNumber.sln

# Run tests
dotnet test NHSNumber.sln

# Run specific test category
dotnet test --filter "TestCategory=Checksum"
```

## Project Structure

```
nhs-number-using-c-sharp/
├── src/NHSNumber.Core/           # Core library
│   ├── NHSNumber.cs              # Main NHS Number struct
│   └── TestableGenerator.cs     # Test number generation
├── tests/NHSNumber.Tests/        # Test suite
│   ├── NHSNumberTests.cs         # Core functionality tests
│   ├── NHSNumberParsingTests.cs  # String parsing tests
│   ├── TestableGeneratorTests.cs # Test generation tests
│   └── ChecksumAlgorithmTests.cs # Checksum validation tests
└── NHSNumber.sln                 # Solution file
```

## Quality Assurance

This implementation follows:
- **Test-Driven Development** with comprehensive test coverage
- **Clean Code** principles (readable, maintainable, well-documented)
- **SOLID principles** with clear separation of concerns
- **C# best practices** including proper nullable reference types
- **Defensive programming** with proper input validation and error handling

## License

Follows the same permissive licensing as the original Rust implementation.