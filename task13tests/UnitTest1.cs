using task13;
using Xunit;
using System;
using System.IO;
using System.Text.Json;

namespace task13tests;

public class StudentJsonTests
{
    private readonly StudentJsonService _service = new StudentJsonService();

    private Student CreateTestStudent()
    {
        return new Student
        {
            FirstName = "Иван",
            LastName = "Петров",
            BirthDate = new DateTime(2000, 5, 15),
            Grades = new System.Collections.Generic.List<Subject>
            {
                new Subject { Name = "Математика", Grade = 5 },
                new Subject { Name = "Физика", Grade = 4 },
                new Subject { Name = "Программирование", Grade = 5 }
            }
        };
    }

    [Fact]
    public void Serialize_ValidStudent_ReturnsJson()
    {
        // Arrange
        var student = CreateTestStudent();

        // Act
        var json = _service.Serialize(student);

        // Assert
        Assert.Contains("Иван", json);
        Assert.Contains("Петров", json);
        Assert.Contains("2000-05-15", json);
        Assert.Contains("Математика", json);
        Assert.Contains("5", json);
    }

    [Fact]
    public void Serialize_IgnoresNullValues()
    {
        // Arrange
        var student = new Student
        {
            FirstName = "Иван",
            LastName = null, // должен быть проигнорирован
            BirthDate = new DateTime(2000, 5, 15)
        };

        // Act
        var json = _service.Serialize(student);

        // Assert
        Assert.DoesNotContain("LastName", json);
    }

    [Fact]
    public void Deserialize_ValidJson_ReturnsStudent()
    {
        // Arrange
        var json = @"{
            ""FirstName"": ""Анна"",
            ""LastName"": ""Сидорова"",
            ""BirthDate"": ""1999-12-01"",
            ""Grades"": [
                { ""Name"": ""Химия"", ""Grade"": 4 },
                { ""Name"": ""Биология"", ""Grade"": 5 }
            ]
        }";

        // Act
        var student = _service.Deserialize(json);

        // Assert
        Assert.Equal("Анна", student.FirstName);
        Assert.Equal("Сидорова", student.LastName);
        Assert.Equal(new DateTime(1999, 12, 1), student.BirthDate);
        Assert.Equal(2, student.Grades.Count);
        Assert.Equal("Химия", student.Grades[0].Name);
        Assert.Equal(4, student.Grades[0].Grade);
    }

    [Fact]
    public void Deserialize_InvalidDate_ThrowsException()
    {
        // Arrange
        var json = @"{
            ""FirstName"": ""Анна"",
            ""LastName"": ""Сидорова"",
            ""BirthDate"": ""1999-13-45"",
            ""Grades"": []
        }";

        // Act & Assert
        Assert.Throws<JsonException>(() => _service.Deserialize(json));
    }

    [Fact]
    public void Deserialize_MissingFirstName_ThrowsException()
    {
        // Arrange
        var json = @"{
            ""LastName"": ""Сидорова"",
            ""BirthDate"": ""1999-12-01"",
            ""Grades"": []
        }";

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Deserialize(json));
        Assert.Contains("Имя не может быть пустым", exception.Message);
    }

    [Fact]
    public void Deserialize_InvalidGrade_ThrowsException()
    {
        // Arrange
        var json = @"{
            ""FirstName"": ""Анна"",
            ""LastName"": ""Сидорова"",
            ""BirthDate"": ""1999-12-01"",
            ""Grades"": [
                { ""Name"": ""Химия"", ""Grade"": 6 }
            ]
        }";

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => _service.Deserialize(json));
        Assert.Contains("Недопустимая оценка 6", exception.Message);
    }

    [Fact]
    public void SaveToFile_And_LoadFromFile_WorksCorrectly()
    {
        // Arrange
        var student = CreateTestStudent();
        var tempFile = Path.GetTempFileName();

        try
        {
            // Act
            _service.SaveToFile(student, tempFile);
            var loadedStudent = _service.LoadFromFile(tempFile);

            // Assert
            Assert.Equal(student.FirstName, loadedStudent.FirstName);
            Assert.Equal(student.LastName, loadedStudent.LastName);
            Assert.Equal(student.BirthDate, loadedStudent.BirthDate);
            Assert.Equal(student.Grades.Count, loadedStudent.Grades.Count);
            Assert.Equal(student.Grades[0].Name, loadedStudent.Grades[0].Name);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    [Fact]
    public void LoadFromFile_NonExistentFile_ThrowsException()
    {
        // Arrange
        var invalidPath = Path.Combine(Path.GetTempPath(), "non_existent_file.json");

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => _service.LoadFromFile(invalidPath));
    }

    [Fact]
    public void Deserialize_NullJson_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.Deserialize(null));
    }

    [Fact]
    public void Serialize_NullStudent_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _service.Serialize(null));
    }
}