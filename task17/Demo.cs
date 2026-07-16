using System;
using System.Threading;

namespace task17;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("Демонстрация работы планировщика с длительными операциями\n");

        // Создаём планировщик и поток
        var scheduler = new RoundRobinScheduler();
        using var server = new ServerThread(scheduler);

        // Создаём 5 экземпляров TestCommand (каждый требует 3 вызова)
        for (int i = 1; i <= 5; i++)
        {
            var command = new TestCommand(i, maxCalls: 3);
            server.EnqueueCommand(command);
            Console.WriteLine($"Добавлена команда TestCommand с id={i}");
        }

        Console.WriteLine("\nВсе команды добавлены. Начинаем выполнение...\n");

        // Ждём, пока все команды выполнятся (3 вызова * 5 команд = 15 вызовов)
        // Каждый вызов занимает ~50 мс, ждём с запасом
        Thread.Sleep(2000);

        Console.WriteLine("\nДемонстрация HardStop");
        
        // Добавляем ещё одну команду, чтобы показать, что HardStop прерывает выполнение
        var extraCommand = new TestCommand(99, maxCalls: 5);
        server.EnqueueCommand(extraCommand);
        Console.WriteLine("Добавлена команда TestCommand с id=99");

        // Даём немного времени на начало выполнения
        Thread.Sleep(200);

        // Выполняем HardStop
        Console.WriteLine("\nВыполняется HardStop...");
        server.RequestHardStop();
        server.Join();

        Console.WriteLine("\nПоток остановлен. Вывод завершён.");
        Console.WriteLine($"Состояние команды id=99: выполнено {extraCommand.Counter} из {extraCommand.TotalSteps} вызовов");
    }
}