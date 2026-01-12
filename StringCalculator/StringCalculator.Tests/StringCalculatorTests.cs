using StringCalculator.Core.Exceptions;
using StringCalculator.Core.Interfaces;
using StringCalculator.Core.Services;
using Xunit;

namespace StringCalculator.Tests;

public class StringCalculatorTests
{
    private readonly Core.Services.StringCalculator _calculator;

    public StringCalculatorTests()
    {
        _calculator = new Core.Services.StringCalculator();
    }

    [Fact]
    public void Add_EmptyString_ReturnsZero()
    {
        var result = _calculator.Add("");
        Assert.Equal(0, result);
    }

    [Fact]
    public void Add_SingleNumber_ReturnsThatNumber()
    {
        var result = _calculator.Add("20");
        Assert.Equal(20, result);
    }

    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        var result = _calculator.Add("1,500");
        Assert.Equal(501, result);
    }

    [Fact]
    public void Add_MissingNumber_ConvertsToZero()
    {
        var result = _calculator.Add("5,");
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_InvalidNumber_ConvertsToZero()
    {
        var result = _calculator.Add("5,tytyt");
        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_MultipleNumbers_ReturnsSum()
    {
        var result = _calculator.Add("1,2,3,4,5,6,7,8,9,10,11,12");
        Assert.Equal(78, result);
    }

    [Fact]
    public void Add_WithNewlineDelimiter_ReturnsSum()
    {
        var result = _calculator.Add("1\n2,3");
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_WithMultipleNegativeNumbers_ThrowsException()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("1,-2,3,-4"));
        Assert.Contains(-2, exception.NegativeNumbers);
        Assert.Contains(-4, exception.NegativeNumbers);
    }

    [Fact]
    public void Add_NumberGreaterThan1000_IsIgnored()
    {
        var result = _calculator.Add("2,1001,6");
        Assert.Equal(8, result);
    }

    [Fact]
    public void Add_Number1000_IsIncluded()
    {
        var result = _calculator.Add("2,1000,6");
        Assert.Equal(1008, result);
    }

    // Requirement 6: Tests for custom single character delimiter
    [Fact]
    public void Add_WithCustomDelimiter_Hash_ReturnsSum()
    {
        var result = _calculator.Add("//#\n2#5");
        Assert.Equal(7, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_Semicolon_ReturnsSum()
    {
        var result = _calculator.Add("//;\n1;2;3");
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_Pipe_ReturnsSum()
    {
        var result = _calculator.Add("//|\n10|20|30");
        Assert.Equal(60, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_AndInvalidNumber_ReturnsSum()
    {
        var result = _calculator.Add("//,\n2,ff,100");
        Assert.Equal(102, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_IgnoresDefaultDelimiters()
    {
        var result = _calculator.Add("//;\n1;2,3");
        // Comma is not a delimiter, so "2,3" is invalid and becomes 0
        Assert.Equal(1, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_AndNumbersGreaterThan1000_Ignored()
    {
        var result = _calculator.Add("//;\n2;1001;6");
        Assert.Equal(8, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_AndNegativeNumbers_ThrowsException()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("//;\n1;-2;3"));
        Assert.Contains(-2, exception.NegativeNumbers);
    }
}
