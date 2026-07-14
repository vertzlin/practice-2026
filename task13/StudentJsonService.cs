using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace task13;

public class StudentJsonService
{
    private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
    {
        // Игнорируем null-значения
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        // Красивое форматирование
        WriteIndented = true,
        // Кастомный формат даты
        Converters = { new JsonStringEnumConverter() }
    };

    // Сериализация в JSON
    public string Serialize(Student student)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student));

        // Используем кастомный конвертер для DateTime
        var options = new JsonSerializerOptions(_options);
        options.Converters.Add(new CustomDateTimeConverter());
        
        return JsonSerializer.Serialize(student, options);
    }

    // Десериализация из JSON
    public Student Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new ArgumentException("JSON не может быть пустым", nameof(json));

        var options = new JsonSerializerOptions(_options);
        options.Converters.Add(new CustomDateTimeConverter());

        var student = JsonSerializer.Deserialize<Student>(json, options);
        
        if (student == null)
            throw new InvalidOperationException("Не удалось десериализовать объект");

        // Валидация
        ValidateStudent(student);

        return student;
    }

    // Сохранение в файл
    public void SaveToFile(Student student, string filePath)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student));
        
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

        var json = Serialize(student);
        File.WriteAllText(filePath, json);
    }

    // Загрузка из файла
    public Student LoadFromFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл '{filePath}' не найден");

        var json = File.ReadAllText(filePath);
        return Deserialize(json);
    }

    // Валидация данных
    private void ValidateStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.FirstName))
            throw new InvalidOperationException("Имя не может быть пустым");

        if (string.IsNullOrWhiteSpace(student.LastName))
            throw new InvalidOperationException("Фамилия не может быть пустой");

        if (student.BirthDate > DateTime.Now)
            throw new InvalidOperationException("Дата рождения не может быть в будущем");

        if (student.BirthDate < new DateTime(1900, 1, 1))
            throw new InvalidOperationException("Дата рождения не может быть раньше 1900 года");

        if (student.Grades == null)
            throw new InvalidOperationException("Список оценок не может быть null");

        foreach (var grade in student.Grades)
        {
            if (string.IsNullOrWhiteSpace(grade.Name))
                throw new InvalidOperationException("Название предмета не может быть пустым");
            
            if (grade.Grade < 0 || grade.Grade > 5)
                throw new InvalidOperationException($"Недопустимая оценка {grade.Grade} для предмета {grade.Name}");
        }
    }
}