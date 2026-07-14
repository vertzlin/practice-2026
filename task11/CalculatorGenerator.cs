using System;

namespace task11;

public static class CalculatorGenerator
{
    // Шаблон класса Calculator
    public const string CalculatorCode = @"
using System;

public class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Minus(int a, int b) => a - b;
    public int Mul(int a, int b) => a * b;
    public int Div(int a, int b) => a / b;
}
";

    // Генерирует класс Calculator и возвращает экземпляр
    public static dynamic CreateCalculator()
    {
        var type = ClassGenerator.GenerateClass(CalculatorCode);
        return ClassGenerator.CreateInstance(type);
    }
}