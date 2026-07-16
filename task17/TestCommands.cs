using System;
using System.Threading;

namespace task17;

// Обычная команда, которая ничего не делает
public class EmptyCommand : ICommand
{
    public void Execute()
    {
        // Пустая команда
    }
}

// Команда, которая выполняется некоторое время
public class DelayedCommand : ICommand
{
    private readonly int _delayMs;

    public DelayedCommand(int delayMs)
    {
        _delayMs = delayMs;
    }

    public void Execute()
    {
        Thread.Sleep(_delayMs);
    }
}

// Команда, которая выбрасывает исключение
public class ExceptionCommand : ICommand
{
    private readonly string _message;

    public ExceptionCommand(string message = "Test exception")
    {
        _message = message;
    }

    public void Execute()
    {
        throw new InvalidOperationException(_message);
    }
}

public class LongRunningCommand : ILongRunningCommand
{
    private int _progress;
    private readonly int _totalSteps;
    private readonly int _delayPerStep;

    public LongRunningCommand(int totalSteps = 5, int delayPerStep = 50)
    {
        _totalSteps = totalSteps;
        _delayPerStep = delayPerStep;
        _progress = 0;
    }

    public bool IsCompleted => _progress >= _totalSteps;

    public void Reset()
    {
        _progress = 0;
    }

    public void Execute()
    {
        if (IsCompleted)
            return;

        _progress++;
        Thread.Sleep(_delayPerStep);
    }

    public int Progress => _progress;
    public int TotalSteps => _totalSteps;
}