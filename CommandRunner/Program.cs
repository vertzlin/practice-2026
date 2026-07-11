using System;
using System.IO;
using System.Reflection;
using System.Linq;
using CommandLib;

namespace CommandRunner;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Динамическая загрузка команд ===\n");

        if (args.Length == 0)
        {
            Console.WriteLine("Использование: CommandRunner <путь_к_DLL>");
            Console.WriteLine("Пример: CommandRunner ./FileSystemCommands.dll");
            return;
        }

        string dllPath = args[0];
        
        if (!File.Exists(dllPath))
        {
            Console.WriteLine($"Файл '{dllPath}' не найден.");
            return;
        }

        try
        {
            var assembly = Assembly.LoadFrom(dllPath);
            
            var commandTypes = assembly.GetTypes()
                .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .ToList();

            if (commandTypes.Count == 0)
            {
                Console.WriteLine("В сборке не найдено команд.");
                return;
            }

            Console.WriteLine($"Найдено {commandTypes.Count} команд:\n");

            foreach (var type in commandTypes)
            {
                Console.WriteLine($"Команда: {type.Name}");
                
                // Пробуем создать экземпляр с параметрами
                ICommand command = null;
                var constructors = type.GetConstructors();
                
                foreach (var ctor in constructors)
                {
                    var parameters = ctor.GetParameters();
                    if (parameters.Length == 0)
                    {
                        command = (ICommand)Activator.CreateInstance(type);
                        break;
                    }
                    else if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
                    {
                        Console.Write($"  Введите путь: ");
                        string param = Console.ReadLine();
                        command = (ICommand)Activator.CreateInstance(type, param);
                        break;
                    }
                    else if (parameters.Length == 2 && 
                             parameters[0].ParameterType == typeof(string) &&
                             parameters[1].ParameterType == typeof(string))
                    {
                        Console.Write($"  Введите путь: ");
                        string param1 = Console.ReadLine();
                        Console.Write($"  Введите маску: ");
                        string param2 = Console.ReadLine();
                        command = (ICommand)Activator.CreateInstance(type, param1, param2);
                        break;
                    }
                }

                if (command != null)
                {
                    Console.WriteLine("  Выполнение:");
                    command.Execute();
                }
                else
                {
                    Console.WriteLine("  Не удалось создать команду.");
                }
                
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}