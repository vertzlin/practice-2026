using System;
using System.Diagnostics;
using System.IO;
using task14;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Исследование производительности вычисления интеграла\n");

        // 1. Определяем оптимальный шаг
        Console.WriteLine("1. Поиск оптимального шага...");
        var (optimalStep, error, timeMs) = PerformanceTester.FindOptimalStep();
        Console.WriteLine($"   Оптимальный шаг: {optimalStep:E2}");
        Console.WriteLine($"   Ошибка: {error:E4}");
        Console.WriteLine($"   Время: {timeMs} мс\n");

        // 2. Определяем оптимальное количество потоков
        Console.WriteLine("2. Поиск оптимального количества потоков...");
        var (optimalThreads, threadTime) = PerformanceTester.FindOptimalThreads(optimalStep);
        Console.WriteLine($"   Оптимальное количество потоков: {optimalThreads}");
        Console.WriteLine($"   Время: {threadTime} мс\n");

        // 3. Сравниваем с однопоточной версией
        Console.WriteLine("3. Сравнение однопоточной и многопоточной версий...");
        var (singleTime, multiTime, speedup, percentDiff) = 
            PerformanceTester.CompareVersions(optimalStep, optimalThreads);
        
        Console.WriteLine($"   Однопоточная версия (среднее): {singleTime:F2} мс");
        Console.WriteLine($"   Многопоточная версия (среднее): {multiTime:F2} мс");
        Console.WriteLine($"   Ускорение: {speedup:F2}x");
        Console.WriteLine($"   Разница: {percentDiff:F2}%\n");

        // 4. Сохраняем результаты
        string filename = "optimization_results.txt";
        PerformanceTester.SaveResults(filename, optimalStep, optimalThreads, 
            singleTime, multiTime, speedup, percentDiff);
        Console.WriteLine($"4. Результаты сохранены в файл: {filename}\n");

        // 5. Генерируем данные для графика
        Console.WriteLine("5. Данные для графика (потоки, время):");
        Console.WriteLine(PerformanceTester.GeneratePlotData(optimalStep));

        // 6. Выводим заключение
        Console.WriteLine("\nЗаключение");
        if (percentDiff > 15)
        {
            Console.WriteLine($"Многопоточная версия значительно быстрее ({percentDiff:F2}%)");
        }
        else if (percentDiff > 0)
        {
            Console.WriteLine($"Многопоточная версия незначительно быстрее ({percentDiff:F2}%) — требуется оптимизация");
        }
        else
        {
            Console.WriteLine($"Многопоточная версия медленнее ({percentDiff:F2}%) — требуется оптимизация");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        // Построение графика
        double[] xs = {1, 2, 4, 6, 8, 10, 12, 16, 20, 24, 32};
        double[] ys = {15.00, 7.67, 4.00, 4.00, 4.00, 4.00, 3.67, 3.33, 3.67, 4.00, 3.67};

        var plot = new ScottPlot.Plot();
        plot.Add.Scatter(xs, ys);
        plot.Title($"Оптимальное число потоков: 8, время: 4.40 мс");
        plot.XLabel("Количество потоков");
        plot.YLabel("Время выполнения (мс)");

        // Сохраняем график в файл
        plot.SavePng("graph.png", 800, 600);
        Console.WriteLine("График сохранён в graph.png");
        Console.ReadKey();
    }
}