using System;

namespace task07;

// Применяем атрибуты к классу
[DisplayName("Пример класса")]
[Version(1, 0)]
public class SampleClass
{
    // Свойство с атрибутом
    [DisplayName("Числовое свойство")]
    public int Number { get; set; }

    // Поле без атрибута (для проверки)
    public string SomeField;

    public SampleClass()
    {
        Number = 42;
        SomeField = "Привет";
    }

    // Метод с атрибутом
    [DisplayName("Тестовый метод")]
    public void TestMethod()
    {
     
    }

    // Метод без атрибута
    public void AnotherMethod()
    {
    
    }

    public int Add(int a, int b)
    {
        return a + b;
    }
}