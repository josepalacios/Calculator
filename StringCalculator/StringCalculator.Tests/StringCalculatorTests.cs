using StringCalculator.Core.Exceptions;
using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Models;
using StringCalculator.Core.Services;
using System.Text.RegularExpressions;

namespace StringCalculator.Tests;

public class StringCalculatorTests
{
    private ICalculator CreateCalculator(CalculatorOptions? options = null)
    {
        options ??= new CalculatorOptions();
        var delimiterParser = new DelimiterParser(options);
        var numberParser = new NumberParser(options);
        var validator = new NegativeNumberValidator(options);
        return new Core.Services.StringCalculator(delimiterParser, numberParser, validator);
    }

    [Fact]
    public void Add_EmptyString_ReturnsZero()
    {
        var calculator = CreateCalculator();
        var result = calculator.Add("");
        Assert.Equal(0, result);
    }

    [Fact]
    public void Add_MultipleNumbers_ReturnsSum()
    {
        var calculator = CreateCalculator();
        var result = calculator.Add("1,2,3,4,5,6,7,8,9,10,11,12");
        Assert.Equal(78, result);
    }

    [Fact]
    public void Add_WithNewlineDelimiter_ReturnsSum()
    {
        var calculator = CreateCalculator();
        var result = calculator.Add("1\n2,3");
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_WithMultipleNegativeNumbers_ThrowsException()
    {
        var calculator = CreateCalculator();
        var exception = Assert.Throws<NegativeNumberException>(() => calculator.Add("1,-2,3,-4"));
        Assert.Contains(-2, exception.NegativeNumbers);
        Assert.Contains(-4, exception.NegativeNumbers);
    }

    [Fact]
    public void Add_NumberGreaterThan1000_IsIgnored()
    {
        var calculator = CreateCalculator();
        var result = calculator.Add("2,1001,6");
        Assert.Equal(8, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_Hash_ReturnsSum()
    {
        var calculator = CreateCalculator();
        var result = calculator.Add("//#\n2#5");
        Assert.Equal(7, result);
    }

    [Fact]
    public void Add_WithCustomDelimiterAnyLength_ThreeStars_ReturnsSum()
    {
        var calculator = CreateCalculator();
        var result = calculator.Add("//[***]\n11***22***33");
        Assert.Equal(66, result);
    }

    [Fact]
    public void Add_WithMultipleDelimiters_ReturnsSum()
    {
        var calculator = CreateCalculator();
        var result = calculator.Add("//[*][!!][r9r]\n11r9r22*hh*33!!44");
        Assert.Equal(110, result);
    }

    // Stretch Goal 1: Tests for formula display
    [Fact]
    public void Calculate_ReturnsFormulaString()
    {
        var calculator = CreateCalculator();
        var result = calculator.Calculate("2,,4,rrrr,1001,6");
        Assert.Equal("2+0+4+0+0+6 = 12", result.Formula);
        Assert.Equal(12, result.Result);
    }

    [Fact]
    public void Calculate_EmptyString_ReturnsFormulaZero()
    {
        var calculator = CreateCalculator();
        var result = calculator.Calculate("");
        Assert.Equal("0 = 0", result.Formula);
        Assert.Equal(0, result.Result);
    }

    [Fact]
    public void Calculate_SingleNumber_ReturnsFormula()
    {
        var calculator = CreateCalculator();
        var result = calculator.Calculate("5");
        Assert.Equal("5 = 5", result.Formula);
        Assert.Equal(5, result.Result);
    }

    [Fact]
    public void Calculate_WithCustomDelimiter_ReturnsFormula()
    {
        var calculator = CreateCalculator();
        var result = calculator.Calculate("//#\n2#5#3");
        Assert.Equal("2+5+3 = 10", result.Formula);
        Assert.Equal(10, result.Result);
    }

    [Fact]
    public void Calculate_WithInvalidAndLargeNumbers_ShowsZerosInFormula()
    {
        var calculator = CreateCalculator();
        var result = calculator.Calculate("1,abc,1001,5");
        Assert.Equal("1+0+0+5 = 6", result.Formula);
        Assert.Equal(6, result.Result);
    }

    [Fact]
    public void Calculate_ComplexFormula_ReturnsCorrectFormula()
    {
        var calculator = CreateCalculator();
        var result = calculator.Calculate("//[*][%]\n10*20%30");
        Assert.Equal("10+20+30 = 60", result.Formula);
        Assert.Equal(60, result.Result);
    }

    // Stretch Goal 3: Tests for configurable options
    [Fact]
    public void Calculate_WithCustomUpperBound_IgnoresNumbersAboveBound()
    {
        var options = new CalculatorOptions { UpperBound = 100 };
        var calculator = CreateCalculator(options);

        var result = calculator.Calculate("50,101,25");
        Assert.Equal(75, result.Result);
        Assert.Equal("50+0+25 = 75", result.Formula);
    }

    [Fact]
    public void Calculate_WithNegativesAllowed_AcceptsNegativeNumbers()
    {   
        var options = new CalculatorOptions { DenyNegativeNumbers = false };
        var calculator = CreateCalculator(options);

        var result = calculator.Calculate("10,-5,3");
        Assert.Equal(8, result.Result);
        Assert.Equal("10+-5+3 = 8", result.Formula);
    }

    [Fact]
    public void Calculate_WithCustomAlternateDelimiter_UsesCustomDelimiter()
    {
        var options = new CalculatorOptions { AlternateDelimiter = ";" };
        var calculator = CreateCalculator(options);

        var result = calculator.Calculate("1;2,3");
        Assert.Equal(6, result.Result);
    }

    [Fact]
    public void Calculate_WithAllOptionsCustomized_WorksCorrectly()
    {
        var options = new CalculatorOptions
        {
            UpperBound = 50,
            DenyNegativeNumbers = false,
            AlternateDelimiter = ";"
        };
        var calculator = CreateCalculator(options);

        var result = calculator.Calculate("10;-5,100");
        Assert.Equal(5, result.Result); // 10 + (-5) + 0 (100 > 50)
    }
}
