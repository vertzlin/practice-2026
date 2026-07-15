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