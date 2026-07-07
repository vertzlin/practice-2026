using task05;
using Xunit;
using System.Linq;

namespace task05tests;

public class ClassAnalyzerTests
{
    // Тест 1: список публичных методов
    [Fact]
    public void GetPublicMethods_ReturnsCorrectMethods()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var methods = analyzer.GetPublicMethods().ToList();

        Assert.Contains("Method", methods);
        Assert.Contains("Add", methods);
        Assert.Contains("Concat", methods);
        Assert.Contains("VoidMethod", methods);
    }

    // Тест 2: публичные методы не содержат приватные
    [Fact]
    public void GetPublicMethods_DoesNotContainPrivateMethods()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var methods = analyzer.GetPublicMethods().ToList();

        Assert.DoesNotContain("PrivateMethod", methods);
    }

    // Тест 3: все поля включая приватные
    [Fact]
    public void GetAllFields_IncludesPrivateFields()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var fields = analyzer.GetAllFields().ToList();

        Assert.Contains("_privateField", fields);
        Assert.Contains("_privateIntField", fields);
        Assert.Contains("PublicField", fields);
        Assert.Contains("ProtectedField", fields);
        Assert.Contains("InternalField", fields);
    }

    // Тест 4: свойства
    [Fact]
    public void GetProperties_ReturnsProperties()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var properties = analyzer.GetProperties().ToList();

        Assert.Contains("Property", properties);
        Assert.Contains("Name", properties);
    }

    // Тест 5: проверка атрибута (есть)
    [Fact]
    public void HasAttribute_WithAttribute_ReturnsTrue()
    {
        var analyzer = new ClassAnalyzer(typeof(AttributedClass));
        bool result = analyzer.HasAttribute<SerializableAttribute>();

        Assert.True(result);
    }

    // Тест 6: проверка атрибута (нет)
    [Fact]
    public void HasAttribute_WithoutAttribute_ReturnsFalse()
    {
        var analyzer = new ClassAnalyzer(typeof(NonAttributedClass));
        bool result = analyzer.HasAttribute<SerializableAttribute>();

        Assert.False(result);
    }

    // Тест 7: параметры метода (с параметрами)
    [Fact]
    public void GetMethodParams_WithParameters_ReturnsCorrectInfo()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var result = analyzer.GetMethodParams("Add").ToList();

        Assert.Contains("Return: Int32", result);
        Assert.Contains("Parameters: Int32 a, Int32 b", result);
    }

    // Тест 8: параметры метода (без параметров)
    [Fact]
    public void GetMethodParams_NoParameters_ReturnsCorrectInfo()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var result = analyzer.GetMethodParams("Method").ToList();

        Assert.Contains("Return: Void", result);
        Assert.Contains("Parameters: none", result);
    }

    // Тест 9: несуществующий метод
    [Fact]
    public void GetMethodParams_InvalidMethod_ReturnsEmpty()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var result = analyzer.GetMethodParams("NonExistentMethod").ToList();

        Assert.Empty(result);
    }

    // Тест 10: проверка на null
    [Fact]
    public void Constructor_NullType_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() => new ClassAnalyzer(null));
    }

    // Тест 11: проверка что методы объявлены в классе (без унаследованных)
    [Fact]
    public void GetPublicMethods_DoesNotContainInheritedMethods()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var methods = analyzer.GetPublicMethods().ToList();

        Assert.DoesNotContain("GetType", methods);
        Assert.DoesNotContain("ToString", methods);
        Assert.DoesNotContain("Equals", methods);
        Assert.DoesNotContain("GetHashCode", methods);
    }

    // Тест 12: метод с разными типами параметров
    [Fact]
    public void GetMethodParams_MixedParameters_ReturnsCorrectInfo()
    {
        var analyzer = new ClassAnalyzer(typeof(TestClass));
        var result = analyzer.GetMethodParams("Concat").ToList();

        Assert.Contains("Return: String", result);
        Assert.Contains("Parameters: String str1, String str2", result);
    }
}