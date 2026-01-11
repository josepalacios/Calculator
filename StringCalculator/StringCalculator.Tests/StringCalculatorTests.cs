using StringCalculator.Core.Exceptions;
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
    public void Add_OnlyNewlineDelimiter_ReturnsSum()
    {
        var result = _calculator.Add("1\n2\n3");
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_MixedDelimiters_ReturnsSum()
    {
        var result = _calculator.Add("1\n2,3\n4,5");
        Assert.Equal(15, result);
    }

    [Fact]
    public void Add_WithSingleNegativeNumber_ThrowsException()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("1,-2,3"));
        Assert.Contains(-2, exception.NegativeNumbers);
    }

    [Fact]
    public void Add_WithMultipleNegativeNumbers_ThrowsExceptionWithAllNegatives()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("1,-2,3,-4,-5"));
        Assert.Contains(-2, exception.NegativeNumbers);
        Assert.Contains(-4, exception.NegativeNumbers);
        Assert.Contains(-5, exception.NegativeNumbers);
    }

    // Requirement 5: Tests for numbers greater than 1000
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

    [Fact]
    public void Add_MultipleNumbersGreaterThan1000_AreIgnored()
    {
        var result = _calculator.Add("1,2000,3,5000,4");
        Assert.Equal(8, result);
    }

    [Fact]
    public void Add_OnlyNumbersGreaterThan1000_ReturnsZero()
    {
        var result = _calculator.Add("2000,3000,5000");
        Assert.Equal(0, result);
    }

    [Fact]
    public void Add_MixedValidAndInvalidNumbers_ReturnsSum()
    {
        var result = _calculator.Add("2,abc,1001,6");
        Assert.Equal(8, result);
    }
}
