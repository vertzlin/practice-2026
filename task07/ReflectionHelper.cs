using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace task07;

public static class ReflectionHelper
{
    // Главный метод: анализирует тип и выводит информацию
    public static string PrintTypeInfo(Type type)
    {
        if (type == null)
            throw new ArgumentNullException(nameof(type));

        var result = new StringBuilder();
        result.AppendLine($"=== Анализ класса: {type.Name} ===");

        // 1. Проверяем DisplayName у класса
        var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();
        if (displayNameAttr != null)
        {
            result.AppendLine($"Отображаемое имя: {displayNameAttr.DisplayName}");
        }
        else
        {
            result.AppendLine("Отображаемое имя: не задано");
        }

        // 2. Проверяем Version у класса
        var versionAttr = type.GetCustomAttribute<VersionAttribute>();
        if (versionAttr != null)
        {
            result.AppendLine($"Версия: {versionAttr.GetVersionString()}");
        }
        else
        {
            result.AppendLine("Версия: не задана");
        }

        // 3. Анализируем методы (только публичные, свои)
        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (methods.Length > 0)
        {
            result.AppendLine("\nМетоды:");
            foreach (var method in methods)
            {
                var methodDisplayName = method.GetCustomAttribute<DisplayNameAttribute>();
                string displayName = methodDisplayName != null ? methodDisplayName.DisplayName : "не задано";

                var parameters = method.GetParameters();
                string paramStr = parameters.Length > 0
                    ? string.Join(", ", parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"))
                    : "без параметров";

                result.AppendLine($"  - {method.Name} ({paramStr})");
                result.AppendLine($"    Отображаемое имя: {displayName}");
            }
        }
        else
        {
            result.AppendLine("\nМетоды: нет");
        }

        // 4. Анализируем свойства (только публичные)
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (properties.Length > 0)
        {
            result.AppendLine("\nСвойства:");
            foreach (var prop in properties)
            {
                var propDisplayName = prop.GetCustomAttribute<DisplayNameAttribute>();
                string displayName = propDisplayName != null ? propDisplayName.DisplayName : "не задано";

                result.AppendLine($"  - {prop.Name} ({prop.PropertyType.Name})");
                result.AppendLine($"    Отображаемое имя: {displayName}");
            }
        }
        else
        {
            result.AppendLine("\nСвойства: нет");
        }

        // 5. Поля (для полноты)
        var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        if (fields.Length > 0)
        {
            result.AppendLine("\nПоля (публичные):");
            foreach (var field in fields)
            {
                result.AppendLine($"  - {field.Name} ({field.FieldType.Name})");
            }
        }

        return result.ToString();
    }

    public static bool HasAttribute<T>(Type type) where T : Attribute
    {
        if (type == null)
            throw new ArgumentNullException(nameof(type));
        return type.IsDefined(typeof(T), false);
    }

    public static bool HasAttribute<T>(MethodInfo method) where T : Attribute
    {
        if (method == null)
            throw new ArgumentNullException(nameof(method));
        return method.IsDefined(typeof(T), false);
    }

    public static bool HasAttribute<T>(PropertyInfo property) where T : Attribute
    {
        if (property == null)
            throw new ArgumentNullException(nameof(property));
        return property.IsDefined(typeof(T), false);
    }
}