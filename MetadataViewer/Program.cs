using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;

namespace MetadataViewer;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Просмотр метаданных библиотеки ===\n");

        if (args.Length == 0)
        {
            Console.WriteLine("Использование: MetadataViewer <путь_к_DLL>");
            Console.WriteLine("Пример: MetadataViewer ./FileSystemCommands.dll");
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
            
            Console.WriteLine($"Сборка: {assembly.GetName().Name}");
            Console.WriteLine($"Версия: {assembly.GetName().Version}");
            Console.WriteLine($"Расположение: {assembly.Location}");
            Console.WriteLine(new string('-', 50));

            var types = assembly.GetTypes();
            var classes = types
                .Where(t => t.IsClass && !t.IsInterface && !t.IsAbstract)
                .OrderBy(t => t.Namespace)
                .ThenBy(t => t.Name)
                .ToList();

            if (classes.Count == 0)
            {
                Console.WriteLine("В сборке не найдено классов.");
                return;
            }

            Console.WriteLine($"Найдено классов: {classes.Count}\n");

            int num = 0;
            foreach (var type in classes)
            {
                num++;
                PrintClassInfo(type, num);
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void PrintClassInfo(Type type, int number)
    {
        Console.WriteLine($"{number}. Класс: {type.Name}");
        Console.WriteLine($"   Полное имя: {type.FullName}");
        Console.WriteLine($"   Пространство имён: {type.Namespace ?? "(глобальное)"}");

        // Атрибуты класса
        var attrs = type.GetCustomAttributes().ToList();
        if (attrs.Any())
        {
            Console.WriteLine($"   Атрибуты ({attrs.Count}):");
            foreach (var attr in attrs)
            {
                var attrType = attr.GetType();
                Console.WriteLine($"      - {attrType.Name}");
                var props = attrType.GetProperties()
                    .Where(p => p.CanRead && p.GetIndexParameters().Length == 0);
                foreach (var prop in props)
                {
                    var value = prop.GetValue(attr);
                    if (value != null)
                        Console.WriteLine($"          {prop.Name}: {value}");
                }
            }
        }
        else
        {
            Console.WriteLine("   Атрибуты: нет");
        }

        // Конструкторы
        var ctors = type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (ctors.Any())
        {
            Console.WriteLine($"   Конструкторы ({ctors.Length}):");
            foreach (var ctor in ctors)
            {
                var pars = ctor.GetParameters();
                string p = pars.Length > 0
                    ? string.Join(", ", pars.Select(x => $"{x.ParameterType.Name} {x.Name}"))
                    : "без параметров";
                Console.WriteLine($"      - {type.Name}({p})");
            }
        }
        else
        {
            Console.WriteLine("   Конструкторы: нет (статический класс)");
        }

        // Методы
        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | 
                                      BindingFlags.Instance | BindingFlags.Static | 
                                      BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName)
            .OrderBy(m => m.Name)
            .ToList();

        if (methods.Any())
        {
            Console.WriteLine($"   Методы ({methods.Count}):");
            foreach (var m in methods)
            {
                var pars = m.GetParameters();
                string p = pars.Length > 0
                    ? string.Join(", ", pars.Select(x => $"{x.ParameterType.Name} {x.Name}"))
                    : "без параметров";
                Console.WriteLine($"      - {m.ReturnType.Name} {m.Name}({p})");
                
                var mAttrs = m.GetCustomAttributes().ToList();
                if (mAttrs.Any())
                {
                    Console.WriteLine($"          Атрибуты: {string.Join(", ", mAttrs.Select(a => a.GetType().Name))}");
                }
            }
        }
        else
        {
            Console.WriteLine("   Методы: нет");
        }
    }
}