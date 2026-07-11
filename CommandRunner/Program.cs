using System;
using System.IO;
using System.Reflection;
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
            // Динамически загружаем сборку
            var assembly = Assembly.LoadFrom(dllPath);
            
            // Находим все классы, реализующие ICommand
            var commandTypes = assembly.GetTypes()
                .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .ToList();

            if (commandTypes.Count == 0)
            {
                Console.WriteLine("В сборке не найдено команд, реализующих ICommand.");
                return;
            }

            Console.WriteLine($"Найдено {commandTypes.Count} команд в сборке:\n");

            foreach (var type in commandTypes)
            {
                Console.WriteLine($"Команда: {type.Name}");
                
                // Создаём экземпляр команды
                // Для простоты используем конструктор без параметров или с параметрами по умолчанию
                ICommand command = null;
                
                // Пробуем создать экземпляр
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
                        // Для команд с одним строковым параметром
                        Console.Write($"  Введите значение для параметра '{parameters[0].Name}': ");
                        string paramValue = Console.ReadLine();
                        command = (ICommand)Activator.CreateInstance(type, paramValue);
                        break;
                    }
                    else if (parameters.Length == 2 && 
                             parameters[0].ParameterType == typeof(string) &&
                             parameters[1].ParameterType == typeof(string))
                    {
                        // Для команд с двумя строковыми параметрами
                        Console.Write($"  Введите значение для параметра '{parameters[0].Name}': ");
                        string param1 = Console.ReadLine();
                        Console.Write($"  Введите значение для параметра '{parameters[1].Name}': ");
                        string param2 = Console.ReadLine();
                        command = (ICommand)Activator.CreateInstance(type, param1, param2);
                        break;
                    }
                }

                if (command != null)
                {
                    Console.WriteLine("  Выполнение команды:");
                    command.Execute();
                }
                else
                {
                    Console.WriteLine("  Не удалось создать экземпляр команды (неподдерживаемый конструктор).");
                }
                
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке сборки: {ex.Message}");
        }
    }
}