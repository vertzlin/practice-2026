using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using PluginLib;

namespace PluginLoader;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Загрузчик плагинов ===\n");

        string pluginsPath = args.Length > 0 ? args[0] : ".";
        
        if (!Directory.Exists(pluginsPath))
        {
            Console.WriteLine($"Папка '{pluginsPath}' не найдена.");
            return;
        }

        try
        {
            var loader = new PluginLoader(pluginsPath);
            loader.LoadPlugins();
            loader.ExecuteAll();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

public class PluginLoader
{
    private readonly string _pluginsPath;
    private readonly List<Type> _pluginTypes = new List<Type>();
    private readonly Dictionary<Type, object> _instances = new Dictionary<Type, object>();
    private readonly List<ICommand> _commands = new List<ICommand>();

    public PluginLoader(string pluginsPath)
    {
        _pluginsPath = pluginsPath;
    }

    public void LoadPlugins()
    {
        var dllFiles = Directory.GetFiles(_pluginsPath, "*.dll");
        
        Console.WriteLine($"Найдено DLL: {dllFiles.Length}\n");

        foreach (var dll in dllFiles)
        {
            try
            {
                Console.WriteLine($"Загрузка: {Path.GetFileName(dll)}");
                var assembly = Assembly.LoadFrom(dll);
                
                // Ищем классы с атрибутом PluginLoad
                var types = assembly.GetTypes()
                    .Where(t => t.IsClass && !t.IsInterface && !t.IsAbstract)
                    .Where(t => t.GetCustomAttribute<PluginLoadAttribute>() != null)
                    .ToList();

                foreach (var type in types)
                {
                    Console.WriteLine($"  Найден плагин: {type.Name}");
                    _pluginTypes.Add(type);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Ошибка загрузки: {ex.Message}");
            }
        }

        Console.WriteLine($"\nВсего найдено плагинов: {_pluginTypes.Count}\n");
    }

    public void ExecuteAll()
    {
        // Сортируем плагины по зависимостям (топологическая сортировка)
        var sortedPlugins = SortByDependencies();

        Console.WriteLine("Порядок выполнения плагинов:");
        foreach (var type in sortedPlugins)
        {
            Console.WriteLine($"  - {type.Name}");
        }
        Console.WriteLine();

        // Создаём экземпляры и выполняем
        foreach (var type in sortedPlugins)
        {
            try
            {
                var instance = CreateInstance(type);
                if (instance != null)
                {
                    _instances[type] = instance;
                    _commands.Add(instance);
                    instance.Execute();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании/выполнении {type.Name}: {ex.Message}");
            }
        }

        Console.WriteLine($"\nВыполнено плагинов: {_commands.Count}");
    }

    private List<Type> SortByDependencies()
    {
        var graph = new Dictionary<Type, List<Type>>();
        var allTypes = new HashSet<Type>(_pluginTypes);

        // Строим граф зависимостей
        foreach (var type in _pluginTypes)
        {
            var deps = new List<Type>();

            // Проверяем конструктор на наличие параметров
            var constructors = type.GetConstructors();
            foreach (var ctor in constructors)
            {
                foreach (var param in ctor.GetParameters())
                {
                    var paramType = param.ParameterType;
                    if (allTypes.Contains(paramType))
                    {
                        deps.Add(paramType);
                    }
                }
            }

            graph[type] = deps.Distinct().ToList();
        }

        // Топологическая сортировка (DFS)
        var visited = new HashSet<Type>();
        var result = new List<Type>();
        var temp = new HashSet<Type>();

        void Dfs(Type node)
        {
            if (temp.Contains(node))
                throw new InvalidOperationException($"Циклическая зависимость для {node.Name}");

            if (visited.Contains(node))
                return;

            temp.Add(node);

            if (graph.ContainsKey(node))
            {
                foreach (var dep in graph[node])
                {
                    if (allTypes.Contains(dep))
                        Dfs(dep);
                }
            }

            temp.Remove(node);
            visited.Add(node);
            result.Add(node);
        }

        foreach (var type in allTypes)
        {
            if (!visited.Contains(type))
                Dfs(type);
        }

        return result;
    }

    private ICommand CreateInstance(Type type)
    {
        var constructors = type.GetConstructors();

        foreach (var ctor in constructors)
        {
            var parameters = ctor.GetParameters();
            var args = new List<object>();

            bool canCreate = true;

            foreach (var param in parameters)
            {
                // Проверяем, можем ли мы предоставить зависимость
                if (_instances.TryGetValue(param.ParameterType, out var dep))
                {
                    args.Add(dep);
                }
                else
                {
                    // Если это не наш плагин, пробуем создать через Activator
                    try
                    {
                        var defaultInstance = Activator.CreateInstance(param.ParameterType);
                        args.Add(defaultInstance);
                    }
                    catch
                    {
                        canCreate = false;
                        break;
                    }
                }
            }

            if (canCreate)
            {
                return (ICommand)Activator.CreateInstance(type, args.ToArray());
            }
        }

        // Если нет подходящего конструктора, пробуем без параметров
        try
        {
            return (ICommand)Activator.CreateInstance(type);
        }
        catch
        {
            Console.WriteLine($"  Не удалось создать экземпляр {type.Name}");
            return null;
        }
    }
}