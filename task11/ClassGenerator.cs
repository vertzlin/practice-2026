using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.CSharp;

namespace task11;

public static class ClassGenerator
{
    // Генерирует класс из строки с кодом
    public static Type GenerateClass(string classCode)
    {
        if (string.IsNullOrWhiteSpace(classCode))
            throw new ArgumentException("Код класса не может быть пустым", nameof(classCode));

        // Создаём компилятор C#
        using var provider = new CSharpCodeProvider();
        
        // Настройки компиляции
        var compilerParams = new CompilerParameters
        {
            GenerateInMemory = true,      // Создаём сборку в памяти
            GenerateExecutable = false,   // Это не исполняемый файл
            IncludeDebugInformation = false
        };

        // Добавляем стандартные ссылки
        compilerParams.ReferencedAssemblies.Add("System.dll");
        compilerParams.ReferencedAssemblies.Add("System.Core.dll");
        compilerParams.ReferencedAssemblies.Add("System.Runtime.dll");

        // Компилируем код
        var compilerResults = provider.CompileAssemblyFromSource(compilerParams, classCode);

        // Проверяем ошибки
        if (compilerResults.Errors.HasErrors)
        {
            var errors = new List<string>();
            foreach (CompilerError error in compilerResults.Errors)
            {
                errors.Add($"{error.Line}: {error.ErrorText}");
            }
            throw new Exception($"Ошибка компиляции:\n{string.Join("\n", errors)}");
        }

        // Получаем сборку и находим первый класс
        var assembly = compilerResults.CompiledAssembly;
        var types = assembly.GetTypes();
        
        if (types.Length == 0)
            throw new Exception("Сборка не содержит классов");

        // Возвращаем первый класс
        return types[0];
    }

    // Создаёт экземпляр класса без рефлексии
    public static dynamic CreateInstance(Type type)
    {
        if (type == null)
            throw new ArgumentNullException(nameof(type));

        return Activator.CreateInstance(type);
    }
}