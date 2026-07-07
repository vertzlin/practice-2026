using task07;
using Xunit;
using System.Reflection;

namespace task07tests;

public class AttributeTests
{
    // Тест 1: проверка DisplayName у класса
    [Fact]
    public void Class_HasDisplayNameAttribute()
    {
        var type = typeof(SampleClass);
        var attribute = type.GetCustomAttribute<DisplayNameAttribute>();
        
        Assert.NotNull(attribute);
        Assert.Equal("Пример класса", attribute.DisplayName);
    }

    // Тест 2: проверка DisplayName у метода
    [Fact]
    public void Method_HasDisplayNameAttribute()
    {
        var method = typeof(SampleClass).GetMethod("TestMethod");
        var attribute = method?.GetCustomAttribute<DisplayNameAttribute>();
        
        Assert.NotNull(method);
        Assert.NotNull(attribute);
        Assert.Equal("Тестовый метод", attribute.DisplayName);
    }

    // Тест 3: проверка DisplayName у свойства
    [Fact]
    public void Property_HasDisplayNameAttribute()
    {
        var prop = typeof(SampleClass).GetProperty("Number");
        var attribute = prop?.GetCustomAttribute<DisplayNameAttribute>();
        
        Assert.NotNull(prop);
        Assert.NotNull(attribute);
        Assert.Equal("Числовое свойство", attribute.DisplayName);
    }

    // Тест 4: проверка Version у класса
    [Fact]
    public void Class_HasVersionAttribute()
    {
        var type = typeof(SampleClass);
        var attribute = type.GetCustomAttribute<VersionAttribute>();
        
        Assert.NotNull(attribute);
        Assert.Equal(1, attribute.Major);
        Assert.Equal(0, attribute.Minor);
        Assert.Equal("1.0", attribute.GetVersionString());
    }

    // Тест 5: проверка работы PrintTypeInfo
    [Fact]
    public void PrintTypeInfo_ReturnsCorrectInfo()
    {
        var result = ReflectionHelper.PrintTypeInfo(typeof(SampleClass));
        
        Assert.Contains("Пример класса", result);
        Assert.Contains("Версия: 1.0", result);
        Assert.Contains("Тестовый метод", result);
        Assert.Contains("Числовое свойство", result);
    }

    // Тест 6: метод без атрибута
    [Fact]
    public void Method_WithoutAttribute_ReturnsNull()
    {
        var method = typeof(SampleClass).GetMethod("AnotherMethod");
        var attribute = method?.GetCustomAttribute<DisplayNameAttribute>();
        Assert.Null(attribute);
    }

    // Тест 7: проверка HasAttribute для класса
    [Fact]
    public void HasAttribute_Class_ReturnsTrue()
    {
        var result = ReflectionHelper.HasAttribute<DisplayNameAttribute>(typeof(SampleClass));
        Assert.True(result);
    }

    // Тест 8: проверка HasAttribute для метода
    [Fact]
    public void HasAttribute_Method_ReturnsTrue()
    {
        var method = typeof(SampleClass).GetMethod("TestMethod");
        var result = ReflectionHelper.HasAttribute<DisplayNameAttribute>(method);
        Assert.True(result);
    }

    // Тест 9: проверка HasAttribute для свойства
    [Fact]
    public void HasAttribute_Property_ReturnsTrue()
    {
        var prop = typeof(SampleClass).GetProperty("Number");
        var result = ReflectionHelper.HasAttribute<DisplayNameAttribute>(prop);
        Assert.True(result);
    }

    // Тест 10: проверка HasAttribute для метода без атрибута
    [Fact]
    public void HasAttribute_MethodWithoutAttribute_ReturnsFalse()
    {
        var method = typeof(SampleClass).GetMethod("Add");
        var result = ReflectionHelper.HasAttribute<DisplayNameAttribute>(method);
        Assert.False(result);
    }

    // Тест 11: проверка на null
    [Fact]
    public void PrintTypeInfo_NullType_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() => ReflectionHelper.PrintTypeInfo(null));
    }
}