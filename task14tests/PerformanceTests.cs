using task14;
using Xunit;
using System;
using System.IO;

namespace task14tests;

public class PerformanceTests
{
    [Fact]
    public void FindOptimalStep_ReturnsValidStep()
    {
        // Act
        var (step, error, timeMs) = PerformanceTester.FindOptimalStep();

        // Assert
        Assert.True(step > 0, "Шаг должен быть положительным");
        Assert.True(error < 1e-4, $"Ошибка {error} должна быть меньше 1e-4");
        Assert.True(timeMs > 0, "Время выполнения должно быть положительным");
    }

    [Fact]
    public void FindOptimalThreads_ReturnsValidCount()
    {
        // Arrange
        double step = 1e-4;

        // Act
        var (threads, timeMs) = PerformanceTester.FindOptimalThreads(step);

        // Assert
        Assert.True(threads >= 1, "Количество потоков должно быть >= 1");
        Assert.True(timeMs > 0, "Время выполнения должно быть положительным");
    }

    [Fact]
    public void CompareVersions_ReturnsCorrectValues()
    {
        // Arrange
        double step = 1e-4;
        int threads = 4;

        // Act
        var (singleTime, multiTime, speedup, percentDiff) = 
            PerformanceTester.CompareVersions(step, threads);

        // Assert
        Assert.True(singleTime > 0, "Время однопоточной версии должно быть положительным");
        Assert.True(multiTime > 0, "Время многопоточной версии должно быть положительным");
        Assert.True(speedup > 0, "Ускорение должно быть положительным");
    }

    [Fact]
    public void SaveResults_CreatesFile()
    {
        // Arrange
        string filename = "test_results.txt";
        double step = 1e-4;
        int threads = 4;
        double singleTime = 100.0;
        double multiTime = 50.0;
        double speedup = 2.0;
        double percentDiff = 50.0;

        try
        {
            // Act
            PerformanceTester.SaveResults(filename, step, threads, 
                singleTime, multiTime, speedup, percentDiff);

            // Assert
            Assert.True(File.Exists(filename));
            var content = File.ReadAllText(filename);
            Assert.Contains("Оптимальный шаг", content);
            Assert.Contains("Оптимальное количество потоков", content);
        }
        finally
        {
            if (File.Exists(filename))
                File.Delete(filename);
        }
    }

    [Fact]
    public void SolveSingleThread_ReturnsCorrectValue()
    {
        // Arrange
        Func<double, double> f = x => x;
        double a = 0, b = 5;
        double step = 1e-5;

        // Act
        double result = PerformanceTester.SolveSingleThread(a, b, f, step);

        // Assert
        Assert.Equal(12.5, result, 1e-4);
    }
}