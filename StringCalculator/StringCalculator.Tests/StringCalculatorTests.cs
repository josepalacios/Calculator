using StringCalculator.Core.Exceptions;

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
    public void Add_WithCustomDelimiter_Hash_ReturnsSum()
    {
        var result = _calculator.Add("//#\n2#5");
        Assert.Equal(7, result);
    }

    [Fact]
    public void Add_WithCustomDelimiter_AndInvalidNumber_ReturnsSum()
    {
        var result = _calculator.Add("//,\n2,ff,100");
        Assert.Equal(102, result);
    }

    // Requirement 7: Tests for custom delimiter of any length
    [Fact]
    public void Add_WithCustomDelimiterAnyLength_ThreeStars_ReturnsSum()
    {
        var result = _calculator.Add("//[***]\n11***22***33");
        Assert.Equal(66, result);
    }

    [Fact]
    public void Add_WithCustomDelimiterAnyLength_TwoCharacters_ReturnsSum()
    {
        var result = _calculator.Add("//[##]\n5##10##15");
        Assert.Equal(30, result);
    }

    [Fact]
    public void Add_WithCustomDelimiterAnyLength_LongDelimiter_ReturnsSum()
    {
        var result = _calculator.Add("//[===]\n1===2===3===4");
        Assert.Equal(10, result);
    }

    [Fact]
    public void Add_WithCustomDelimiterAnyLength_AndInvalidNumbers_ReturnsSum()
    {
        var result = _calculator.Add("//[***]\n11***abc***33");
        Assert.Equal(44, result);
    }

    [Fact]
    public void Add_WithCustomDelimiterAnyLength_AndNumbersOver1000_Ignored()
    {
        var result = _calculator.Add("//[***]\n11***2000***33");
        Assert.Equal(44, result);
    }

    [Fact]
    public void Add_WithCustomDelimiterAnyLength_AndNegatives_ThrowsException()
    {
        var exception = Assert.Throws<NegativeNumberException>(() => _calculator.Add("//[***]\n11***-22***33"));
        Assert.Contains(-22, exception.NegativeNumbers);
    }

    [Fact]
    public void Add_WithSingleCharCustomDelimiter_StillWorks()
    {
        var result = _calculator.Add("//;\n1;2;3");
        Assert.Equal(6, result);
    }
}
