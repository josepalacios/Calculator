# String Calculator

A robust string calculator implementation in C# .NET 9 following SOLID principles.

## Features

### Core Requirements
1. ✅ Support maximum of 2 numbers (Requirement 1)
2. ✅ Unlimited numbers support (Requirement 2)
3. ✅ Newline delimiter support (Requirement 3)
4. ✅ Negative number validation (Requirement 4)
5. ✅ Ignore numbers > 1000 (Requirement 5)
6. ✅ Custom single character delimiter (Requirement 6)
7. ✅ Custom delimiter of any length (Requirement 7)
8. ✅ Multiple custom delimiters (Requirement 8)

### Stretch Goals
1. ✅ Display calculation formula
2. ✅ Process entries until Ctrl+C
3. ✅ Configurable options via arguments
4. ✅ Dependency Injection
5. ⚠️ Additional operations (extensible architecture ready)

## Architecture

### SOLID Principles Applied

- **Single Responsibility Principle**: Each class has one clear responsibility
  - `DelimiterParser`: Parses delimiters from input
  - `NumberParser`: Extracts and validates numbers
  - `NegativeNumberValidator`: Validates negative numbers
  - `StringCalculator`: Orchestrates the calculation

- **Open/Closed Principle**: Easy to extend with new validators or parsers without modifying existing code

- **Liskov Substitution Principle**: All implementations follow their interfaces correctly

- **Interface Segregation Principle**: Small, focused interfaces (IDelimiterParser, INumberParser, INumberValidator)

- **Dependency Inversion Principle**: High-level modules depend on abstractions, not concrete implementations

### Project Structure

```
StringCalculator/
├── StringCalculator.Core/           # Domain layer
│   ├── Interfaces/                  # Abstractions
│   ├── Models/                      # Domain models
│   ├── Services/                    # Business logic
│   └── Exceptions/                  # Custom exceptions
├── StringCalculator.Console/        # Presentation layer
│   └── Program.cs                   # Entry point with DI
└── StringCalculator.Tests/          # Test layer
    └── Unit tests for all components
```

## Getting Started

### Prerequisites
- .NET 9 SDK

### Building the Project

```bash
# Clone the repository
git clone <your-repo-url>
cd StringCalculator

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests
dotnet test

# Run the application
dotnet run --project StringCalculator.Console
```

### Usage Examples

#### Basic Usage
```bash
# Run with default configuration
dotnet run --project StringCalculator.Console

# Enter expressions
Enter expression: 1,2,3
Result: 6
Formula: 1+2+3 = 6
```

#### With Custom Delimiters
```bash
# Single custom delimiter
Enter expression: //#\n2#5
Result: 7
Formula: 2+5 = 7

# Delimiter of any length
Enter expression: //[***]\n11***22***33
Result: 66
Formula: 11+22+33 = 66

# Multiple delimiters
Enter expression: //[*][!!][r9r]\n11r9r22*33!!44
Result: 110
Formula: 11+22+33+44 = 110
```

#### Command Line Options
```bash
# Allow negative numbers
dotnet run --project StringCalculator.Console -- --allow-negatives

# Custom upper bound
dotnet run --project StringCalculator.Console -- --upper-bound 500

# Custom alternate delimiter
dotnet run --project StringCalculator.Console -- --alternate-delimiter ";"

# Combine options
dotnet run --project StringCalculator.Console -- --allow-negatives --upper-bound 500
```

#### Help
```bash
dotnet run --project StringCalculator.Console -- --help
```

## Running Tests

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run with code coverage
dotnet test /p:CollectCoverage=true
```

## Git Commit Strategy

Each requirement is implemented as a separate commit:

1. `Initial project setup with .NET 9 console app and test project`
2. `Requirement 1: Add basic calculator with max 2 numbers support`
3. `Requirement 2: Remove maximum constraint for numbers`
4. `Requirement 3: Support newline as delimiter`
5. `Requirement 4: Deny negative numbers with exception`
6. `Requirement 5: Ignore numbers greater than 1000`
7. `Requirement 6: Support single custom delimiter`
8. `Requirement 7: Support custom delimiter of any length`
9. `Requirement 8: Support multiple custom delimiters`
10. `Stretch Goal 1: Display calculation formula`
11. `Stretch Goal 2: Process entries until Ctrl+C`
12. `Stretch Goal 3: Accept configuration arguments`
13. `Stretch Goal 4: Implement dependency injection`

## Design Decisions

### Separation of Concerns
- **Core Layer**: Contains all business logic, independent of infrastructure
- **Console Layer**: Thin presentation layer, only handles user interaction
- **Test Layer**: Comprehensive unit tests for all components

### Extensibility
The architecture allows easy addition of:
- New validators (implement `INumberValidator`)
- New parsers (implement `IDelimiterParser` or `INumberParser`)
- New operations (extend `ICalculator`)

### Configuration
Uses the Options pattern for flexible configuration:
- `CalculatorOptions` centralizes all configurable behaviors
- Easy to extend with new configuration options
- Command-line arguments parsed and injected via DI

## Test Coverage

- **Unit Tests**: All core services have dedicated unit tests
- **Integration Tests**: Complex scenarios with multiple features combined
- **Edge Cases**: Empty strings, invalid numbers, missing delimiters, etc.

## Future Enhancements

- [ ] Support for subtraction, multiplication, and division operations
- [ ] Persist calculation history
- [ ] Web API interface
- [ ] Performance optimizations for very large inputs
- [ ] More sophisticated error reporting

## License

MIT

---

# .gitignore

```
## Ignore Visual Studio temporary files, build results, and
## files generated by popular Visual Studio add-ons.

# User-specific files
*.rsuser
*.suo
*.user
*.userosscache
*.sln.docstates

# Build results
[Dd]ebug/
[Dd]ebugPublic/
[Rr]elease/
[Rr]eleases/
x64/
x86/
[Ww][Ii][Nn]32/
[Aa][Rr][Mm]/
[Aa][Rr][Mm]64/
bld/
[Bb]in/
[Oo]bj/
[Ll]og/
[Ll]ogs/

# Visual Studio cache/options directory
.vs/

# MSTest test Results
[Tt]est[Rr]esult*/
[Bb]uild[Ll]og.*

# NUnit
*.VisualState.xml
TestResult.xml
nunit-*.xml

# .NET Core
project.lock.json
project.fragment.lock.json
artifacts/

# ASP.NET Scaffolding
ScaffoldingReadMe.txt

# Files built by Visual Studio
*_i.c
*_p.c
*_h.h
*.ilk
*.meta
*.obj
*.iobj
*.pch
*.pdb
*.ipdb
*.pgc
*.pgd
*.rsp
*.sbr
*.tlb
*.tli
*.tlh
*.tmp
*.tmp_proj
*_wpftmp.csproj
*.log
*.vspscc
*.vssscc
.builds
*.pidb
*.svclog
*.scc

# Visual Studio profiler
*.psess
*.vsp
*.vspx
*.sap

# ReSharper
_ReSharper*/
*.[Rr]e[Ss]harper
*.DotSettings.user

# JetBrains Rider
.idea/
*.sln.iml

# Visual Studio Code
.vscode/

# Windows image file caches
Thumbs.db
ehthumbs.db

# Folder config file
Desktop.ini

# Mac crap
.DS_Store
```
