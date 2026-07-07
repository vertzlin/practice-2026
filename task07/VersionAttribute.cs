using System;

namespace task07;

// Атрибут для версии класса
// Только для классов
[AttributeUsage(AttributeTargets.Class)]
public class VersionAttribute : Attribute
{
    public int Major { get; }
    public int Minor { get; }

    public VersionAttribute(int major, int minor)
    {
        Major = major;
        Minor = minor;
    }

    public string GetVersionString()
    {
        return $"{Major}.{Minor}";
    }
}