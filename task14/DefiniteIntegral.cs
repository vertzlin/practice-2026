using System;
using System.Threading;
using System.Collections.Generic;

namespace task14;

public static class DefiniteIntegral
{
    /// <summary>
    /// Вычисление определённого интеграла методом трапеций в несколько потоков
    /// </summary>
    /// <param name="a">Нижняя граница</param>
    /// <param name="b">Верхняя граница</param>
    /// <param name="function">Подынтегральная функция</param>
    /// <param name="step">Шаг разбиения</param>
    /// <param name="threadsNumber">Количество потоков</param>
    /// <returns>Значение определённого интеграла</returns>
    public static double Solve(
        double a, 
        double b, 
        Func<double, double> function, 
        double step, 
        int threadsNumber)
    {
        if (threadsNumber <= 0)
            throw new ArgumentException("Количество потоков должно быть положительным", nameof(threadsNumber));
        
        if (step <= 0)
            throw new ArgumentException("Шаг должен быть положительным", nameof(step));

        if (a >= b)
            throw new ArgumentException("Нижняя граница должна быть меньше верхней");

        // Общая переменная для суммы (используем Interlocked)
        double totalSum = 0.0;

        // Создаём барьер для синхронизации потоков
        var barrier = new Barrier(threadsNumber);

        // Список потоков
        var threads = new List<Thread>();

        // Рассчитываем длину отрезка для каждого потока
        double totalLength = b - a;
        double segmentLength = totalLength / threadsNumber;

        // Запускаем потоки
        for (int i = 0; i < threadsNumber; i++)
        {
            double left = a + i * segmentLength;
            double right = a + (i + 1) * segmentLength;
            
            // Если это последний поток, берём оставшуюся часть
            if (i == threadsNumber - 1)
                right = b;

            var thread = new Thread(() =>
            {
                try
                {
                    // Вычисляем интеграл на своём отрезке
                    double localSum = 0.0;
                    
                    // Метод трапеций: 
                    // ∫f(x)dx ≈ step * (f(x0)/2 + f(x1) + ... + f(xn-1) + f(xn)/2)
                    double x = left;
                    localSum += function(x) / 2.0; // Первая точка

                    while (x < right - step)
                    {
                        x += step;
                        if (x > right) x = right;
                        localSum += function(x);
                    }

                    // Последняя точка (если ещё не добавлена)
                    if (Math.Abs(x - right) > 1e-12)
                    {
                        localSum += function(right);
                    }
                    else
                    {
                        // Если последняя точка уже добавлена, убираем лишнюю половину
                        localSum -= function(right) / 2.0;
                    }

                    localSum *= step;

                    // Атомарно добавляем результат к общей сумме
                    InterlockedAdd(ref totalSum, localSum);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в потоке: {ex.Message}");
                }
                finally
                {
                    // Сигнализируем барьеру, что поток завершил работу
                    barrier.SignalAndWait();
                }
            });

            thread.Start();
            threads.Add(thread);
        }

        // Ожидаем завершения всех потоков через барьер
        // Все потоки уже вызвали SignalAndWait в finally
        // Поэтому основной поток просто ждёт

        // Ждём, пока все потоки завершатся
        foreach (var thread in threads)
        {
            thread.Join();
        }

        return totalSum;
    }

    /// <summary>
    /// Атомарное сложение для double через Interlocked
    /// </summary>
    private static void InterlockedAdd(ref double location, double value)
    {
        double newValue, oldValue;
        do
        {
            oldValue = location;
            newValue = oldValue + value;
        }
        while (Interlocked.CompareExchange(ref location, newValue, oldValue) != oldValue);
    }
    
    /// <summary>
    /// Однопоточное вычисление интеграла (для сравнения с многопоточной версией)
    /// Не использует потоки вообще — чистый последовательный расчёт
    /// </summary>
    public static double SolveSingleThread(
        double a, 
        double b, 
        Func<double, double> function, 
        double step)
    {
        if (step <= 0)
            throw new ArgumentException("Шаг должен быть положительным", nameof(step));
        
        if (a >= b)
            throw new ArgumentException("Нижняя граница должна быть меньше верхней");

        double sum = 0.0;
        double x = a;
        
        // Первая точка: f(x0) / 2
        sum += function(x) / 2.0;

        // Промежуточные точки: f(x1) + f(x2) + ... + f(xn-1)
        while (x < b - step)
        {
            x += step;
            if (x > b) x = b;
            sum += function(x);
        }

        // Последняя точка: f(xn) / 2
        // Проверяем, не добавили ли мы её уже
        if (Math.Abs(x - b) > 1e-12)
        {
            sum += function(b);
        }
        else
        {
            // Если добавили, убираем лишнюю половину
            sum -= function(b) / 2.0;
        }

        sum *= step;
        return sum;
    }
}