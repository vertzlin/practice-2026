using task11;
using Xunit;

namespace task11tests;

public class ClassGeneratorTests
{
    [Fact]
    public void GenerateClass_ValidCode_ReturnsType()
    {
        // Arrange
        var code = @"
using System;

public class TestClass
{
    public int GetValue() => 42;
}";

        // Act
        var type = ClassGenerator.GenerateClass(code);

        // Assert
        Assert.NotNull(type);
        Assert.Equal("TestClass", type.Name);
        
        var instance = Activator.CreateInstance(type);
        var method = type.GetMethod("GetValue");
        var result = method.Invoke(instance, new object[] { });
        
        Assert.Equal(42, result);
    }

    [Fact]
    public void GenerateClass_InvalidCode_ThrowsException()
    {
        // Arrange
        var invalidCode = "public class Test { public int GetValue() => 42;"; // пропущена }

        // Act & Assert
        Assert.Throws<Exception>(() => ClassGenerator.GenerateClass(invalidCode));
    }

    [Fact]
    public void GenerateClass_EmptyCode_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => ClassGenerator.GenerateClass(""));
    }

    [Fact]
    public void CalculatorGenerator_CreatesCalculator()
    {
        // Act
        dynamic calculator = CalculatorGenerator.CreateCalculator();

        // Assert
        Assert.NotNull(calculator);
        Assert.Equal(5, calculator.Add(2, 3));
        Assert.Equal(3, calculator.Minus(5, 2));
        Assert.Equal(6, calculator.Mul(2, 3));
        Assert.Equal(2, calculator.Div(6, 3));
    }

    [Fact]
    public void CalculatorGenerator_AddWorksCorrectly()
    {
        // Arrange
        dynamic calc = CalculatorGenerator.CreateCalculator();

        // Act
        var result = calc.Add(10, 5);

        // Assert
        Assert.Equal(15, result);
    }

    [Fact]
    public void CalculatorGenerator_MinusWorksCorrectly()
    {
        // Arrange
        dynamic calc = CalculatorGenerator.CreateCalculator();

        // Act
        var result = calc.Minus(10, 5);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void CalculatorGenerator_MulWorksCorrectly()
    {
        // Arrange
        dynamic calc = CalculatorGenerator.CreateCalculator();

        // Act
        var result = calc.Mul(10, 5);

        // Assert
        Assert.Equal(50, result);
    }

    [Fact]
    public void CalculatorGenerator_DivWorksCorrectly()
    {
        // Arrange
        dynamic calc = CalculatorGenerator.CreateCalculator();

        // Act
        var result = calc.Div(10, 5);

        // Assert
        Assert.Equal(2, result);
    }

    [Fact]
    public void CalculatorGenerator_DivByZero_ThrowsException()
    {
        // Arrange
        dynamic calc = CalculatorGenerator.CreateCalculator();

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => calc.Div(10, 0));
    }

    [Fact]
    public void CreateInstance_WithNullType_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => ClassGenerator.CreateInstance(null));
    }
}