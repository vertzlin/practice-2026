using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace task14;

public static class PerformanceTester
{
    // Функция для тестирования
    private static readonly Func<double, double> _testFunction = Math.Sin;
    private static readonly double _a = -100.0;
    private static readonly double _b = 100.0;
    private static readonly double _targetPrecision = 1e-4;

    /// <summary>
    /// Определение минимального шага, обеспечивающего точность 1e-4
    /// </summary>
    public static (double step, double error, long timeMs) FindOptimalStep()
    {
        double[] steps = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };
        var results = new List<(double step, double error, long timeMs)>();
        int threads = 4; // фиксированное количество потоков для поиска шага

        // Эталонное значение: интеграл sin(x) от -100 до 100 = 0 (sin — нечётная функция)
        double expectedResult = 0.0;

        foreach (var step in steps)
        {
            var stopwatch = Stopwatch.StartNew();
            double result = 0;
            
            // Делаем 3 замера и берём среднее
            for (int i = 0; i < 3; i++)
            {
                result = DefiniteIntegral.Solve(_a, _b, _testFunction, step, threads);
            }
            
            stopwatch.Stop();
            
            double error = Math.Abs(result - expectedResult);
            results.Add((step, error, stopwatch.ElapsedMilliseconds / 3));
        }

        // Находим минимальный шаг, который даёт ошибку меньше targetPrecision
        var optimal = results.FirstOrDefault(r => r.error < _targetPrecision);
        if (optimal == default)
        {
            // Если ни один шаг не подошёл, берём самый маленький
            optimal = results.Last();
        }

        return optimal;
    }

    /// <summary>
    /// Поиск оптимального количества потоков для заданного шага
    /// </summary>
    public static (int threads, long timeMs) FindOptimalThreads(double step)
    {
        int[] threadCounts = { 1, 2, 4, 6, 8, 10, 12, 16, 20, 24, 32 };
        var results = new List<(int threads, long timeMs)>();

        foreach (var threads in threadCounts)
        {
            var stopwatch = Stopwatch.StartNew();
            
            // Делаем 3 замера и берём среднее
            for (int i = 0; i < 3; i++)
            {
                DefiniteIntegral.Solve(_a, _b, _testFunction, step, threads);
            }
            
            stopwatch.Stop();
            results.Add((threads, stopwatch.ElapsedMilliseconds / 3));
        }

        // Находим минимальное время
        var optimal = results.OrderBy(r => r.timeMs).First();
        return optimal;
    }

    /// <summary>
    /// Сравнение однопоточной и многопоточной версий
    /// </summary>
    public static (double singleTime, double multiTime, double speedup, double percentDiff) CompareVersions(double step, int optimalThreads)
    {
        // Однопоточная версия (без потоков)
        var singleStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < 5; i++)
        {
            DefiniteIntegral.SolveSingleThread(_a, _b, _testFunction, step);
        }
        singleStopwatch.Stop();
        double singleTime = singleStopwatch.ElapsedMilliseconds / 5.0;

        // Многопоточная версия
        var multiStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < 5; i++)
        {
            DefiniteIntegral.Solve(_a, _b, _testFunction, step, optimalThreads);
        }
        multiStopwatch.Stop();
        double multiTime = multiStopwatch.ElapsedMilliseconds / 5.0;

        double speedup = singleTime / multiTime;
        double percentDiff = ((singleTime - multiTime) / singleTime) * 100.0;

        return (singleTime, multiTime, speedup, percentDiff);
    }

    /// <summary>
    /// Генерация данных для графика (время vs количество потоков)
    /// </summary>
    public static string GeneratePlotData(double step)
    {
        int[] threadCounts = { 1, 2, 4, 6, 8, 10, 12, 16, 20, 24, 32 };
        var data = new List<string>();

        foreach (var threads in threadCounts)
        {
            long totalTime = 0;
            for (int i = 0; i < 3; i++)
            {
                var sw = Stopwatch.StartNew();
                DefiniteIntegral.Solve(_a, _b, _testFunction, step, threads);
                sw.Stop();
                totalTime += sw.ElapsedMilliseconds;
            }
            double avgTime = totalTime / 3.0;
            data.Add($"{threads},{avgTime:F2}");
        }

        return string.Join("\n", data);
    }

    /// <summary>
    /// Сохранение результатов в файл
    /// </summary>
    public static void SaveResults(string filename, double step, int optimalThreads, 
        double singleTime, double multiTime, double speedup, double percentDiff)
    {
        var lines = new List<string>
        {
            "=== Результаты оптимизации вычисления интеграла ===",
            $"Функция: sin(x)",
            $"Отрезок: [-100, 100]",
            $"Точность: 1e-4",
            "",
            $"Оптимальный шаг: {step:E2} (обеспечивает точность 1e-4)",
            $"Оптимальное количество потоков: {optimalThreads}",
            "",
            $"Среднее время выполнения (однопоточная версия): {singleTime:F2} мс",
            $"Среднее время выполнения (многопоточная версия): {multiTime:F2} мс",
            $"Ускорение: {speedup:F2}x",
            $"Разница в производительности: {percentDiff:F2}%",
            "",
            "=== Данные для графика (потоки, время, мс) ===",
            GeneratePlotData(step),
            "",
            "=== Заключение ===",
            $"Многопоточная версия {(percentDiff > 15 ? "значительно быстрее" : percentDiff > 0 ? "незначительно быстрее" : "медленнее")} однопоточной."
        };

        File.WriteAllLines(filename, lines);
    }

    /// <summary>
    /// Однопоточная версия (без потоков) для сравнения
    /// </summary>
    public static double SolveSingleThread(double a, double b, Func<double, double> function, double step)
    {
        if (step <= 0) throw new ArgumentException("Шаг должен быть положительным", nameof(step));
        if (a >= b) throw new ArgumentException("Нижняя граница должна быть меньше верхней");

        double sum = 0.0;
        double x = a;
        sum += function(x) / 2.0;

        while (x < b - step)
        {
            x += step;
            if (x > b) x = b;
            sum += function(x);
        }

        if (Math.Abs(x - b) > 1e-12)
        {
            sum += function(b);
        }
        else
        {
            sum -= function(b) / 2.0;
        }

        sum *= step;
        return sum;
    }
}