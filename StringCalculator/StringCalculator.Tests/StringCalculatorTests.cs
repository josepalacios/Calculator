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
        var result = _calculator.Add("1,5000");
        Assert.Equal(5001, result);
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

    // Requirement 4: Tests for negative number validation
    [Fact]
    public void Add_WithSingleNegativeNumber_ThrowsException()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("1,-2,3"));
        Assert.Contains(-2, exception.NegativeNumbers);
        Assert.Single(exception.NegativeNumbers);
    }

    [Fact]
    public void Add_WithMultipleNegativeNumbers_ThrowsExceptionWithAllNegatives()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("1,-2,3,-4,-5"));
        Assert.Contains(-2, exception.NegativeNumbers);
        Assert.Contains(-4, exception.NegativeNumbers);
        Assert.Contains(-5, exception.NegativeNumbers);
        Assert.Equal(3, exception.NegativeNumbers.Count);
    }

    [Fact]
    public void Add_OnlyNegativeNumbers_ThrowsException()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("-1,-2,-3"));
        Assert.Equal(3, exception.NegativeNumbers.Count);
    }

    [Fact]
    public void Add_NegativeNumbersWithNewline_ThrowsException()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("1\n-2,3"));
        Assert.Contains(-2, exception.NegativeNumbers);
    }
}
