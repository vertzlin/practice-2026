using task14;
using Xunit;
using System;

namespace task14tests;

public class DefiniteIntegralTests
{
    // Тест 1: интеграл от x на [-1, 1] = 0
    [Fact]
    public void IntegralOfX_FromMinus1To1_ReturnsZero()
    {
        // Arrange
        Func<double, double> f = x => x;
        double a = -1, b = 1;
        double step = 1e-4;
        int threads = 2;

        // Act
        double result = DefiniteIntegral.Solve(a, b, f, step, threads);

        // Assert
        Assert.Equal(0, result, 1e-4);
    }

    // Тест 2: интеграл от sin(x) на [-1, 1] = 0 (чётная функция)
    [Fact]
    public void IntegralOfSin_FromMinus1To1_ReturnsZero()
    {
        // Arrange
        Func<double, double> f = Math.Sin;
        double a = -1, b = 1;
        double step = 1e-5;
        int threads = 8;

        // Act
        double result = DefiniteIntegral.Solve(a, b, f, step, threads);

        // Assert
        Assert.Equal(0, result, 1e-4);
    }

    // Тест 3: интеграл от x на [0, 5] = 12.5
    [Fact]
    public void IntegralOfX_From0To5_Returns12Point5()
    {
        // Arrange
        Func<double, double> f = x => x;
        double a = 0, b = 5;
        double step = 1e-6;
        int threads = 8;

        // Act
        double result = DefiniteIntegral.Solve(a, b, f, step, threads);

        // Assert
        Assert.Equal(12.5, result, 1e-5);
    }

    // Тест 4: интеграл от x^2 на [0, 2] = 8/3 ≈ 2.6667
    [Fact]
    public void IntegralOfX2_From0To2_Returns8Over3()
    {
        // Arrange
        Func<double, double> f = x => x * x;
        double a = 0, b = 2;
        double step = 1e-5;
        int threads = 4;

        // Act
        double result = DefiniteIntegral.Solve(a, b, f, step, threads);

        // Assert
        Assert.Equal(8.0 / 3.0, result, 1e-4);
    }

    // Тест 5: проверка с одним потоком
    [Fact]
    public void IntegralWithOneThread_ReturnsCorrectValue()
    {
        // Arrange
        Func<double, double> f = x => x;
        double a = 0, b = 5;
        double step = 1e-5;
        int threads = 1;

        // Act
        double result = DefiniteIntegral.Solve(a, b, f, step, threads);

        // Assert
        Assert.Equal(12.5, result, 1e-4);
    }

    // Тест 6: проверка с большим количеством потоков
    [Fact]
    public void IntegralWithManyThreads_ReturnsCorrectValue()
    {
        // Arrange
        Func<double, double> f = x => Math.Sin(x);
        double a = 0, b = Math.PI;
        double step = 1e-6;
        int threads = 16;

        // Act
        double result = DefiniteIntegral.Solve(a, b, f, step, threads);

        // Assert (∫sin(x) от 0 до π = 2)
        Assert.Equal(2.0, result, 1e-4);
    }

    // Тест 7: проверка на некорректное количество потоков
    [Fact]
    public void Solve_InvalidThreads_ThrowsException()
    {
        // Arrange
        Func<double, double> f = x => x;
        double a = 0, b = 1;
        double step = 0.1;
        int threads = 0;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DefiniteIntegral.Solve(a, b, f, step, threads));
    }

    // Тест 8: проверка на некорректный шаг
    [Fact]
    public void Solve_InvalidStep_ThrowsException()
    {
        // Arrange
        Func<double, double> f = x => x;
        double a = 0, b = 1;
        double step = -0.1;
        int threads = 2;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DefiniteIntegral.Solve(a, b, f, step, threads));
    }

    // Тест 9: проверка на некорректные границы
    [Fact]
    public void Solve_InvalidBounds_ThrowsException()
    {
        // Arrange
        Func<double, double> f = x => x;
        double a = 1, b = 0;
        double step = 0.1;
        int threads = 2;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DefiniteIntegral.Solve(a, b, f, step, threads));
    }
}