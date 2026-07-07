using task02;
using Xunit;
using System.Collections.Generic;
using System.Linq;

namespace task02tests;

public class StudentServiceTests
{
    private List<Student> _students;
    private StudentService _service;

    public StudentServiceTests()
    {
        _students = new List<Student>
        {
            new Student 
            { 
                Name = "Иван", 
                Faculty = "ФИТ", 
                Grades = new List<int> { 5, 4, 5 } 
            },
            new Student 
            { 
                Name = "Анна", 
                Faculty = "ФИТ", 
                Grades = new List<int> { 3, 4, 3 } 
            },
            new Student 
            { 
                Name = "Петр", 
                Faculty = "Экономика", 
                Grades = new List<int> { 5, 5, 5 } 
            },
            new Student 
            { 
                Name = "Мария", 
                Faculty = "Экономика", 
                Grades = new List<int> { 4, 4, 4 } 
            },
            new Student 
            { 
                Name = "Сергей", 
                Faculty = "ФИТ", 
                Grades = new List<int> { 2, 3, 2 } 
            }
        };
        _service = new StudentService(_students);
    }

    [Fact]
    public void GetStudentsByFaculty_ReturnsCorrectStudents()
    {
        var result = _service.GetStudentsByFaculty("ФИТ").ToList();
        Assert.Equal(3, result.Count);
        Assert.All(result, s => Assert.Equal("ФИТ", s.Faculty));
    }

    [Fact]
    public void GetStudentsByFaculty_NoStudents_ReturnsEmpty()
    {
        var result = _service.GetStudentsByFaculty("Юриспруденция").ToList();
        Assert.Empty(result);
    }

    [Fact]
    public void GetStudentsWithMinAverageGrade_ReturnsCorrectStudents()
    {
        var result = _service.GetStudentsWithMinAverageGrade(4.0).ToList();
        Assert.Equal(3, result.Count);
        
        var names = result.Select(s => s.Name).ToList();
        Assert.Contains("Иван", names);
        Assert.Contains("Петр", names);
        Assert.Contains("Мария", names);
    }

    [Fact]
    public void GetStudentsWithMinAverageGrade_NoStudents_ReturnsEmpty()
    {
        var result = _service.GetStudentsWithMinAverageGrade(5.5).ToList();
        Assert.Empty(result);
    }

    [Fact]
    public void GetStudentsOrderedByName_ReturnsSortedStudents()
    {
        var result = _service.GetStudentsOrderedByName().ToList();
        Assert.Equal("Анна", result[0].Name);
        Assert.Equal("Иван", result[1].Name);
        Assert.Equal("Мария", result[2].Name);
        Assert.Equal("Петр", result[3].Name);
        Assert.Equal("Сергей", result[4].Name);
    }

    [Fact]
    public void GroupStudentsByFaculty_ReturnsCorrectGroups()
    {
        var groups = _service.GroupStudentsByFaculty();
        Assert.Equal(2, groups.Count);
        Assert.Equal(3, groups["ФИТ"].Count());
        Assert.Equal(2, groups["Экономика"].Count());
    }

    [Fact]
    public void GetFacultyWithHighestAverageGrade_ReturnsCorrectFaculty()
    {
        var result = _service.GetFacultyWithHighestAverageGrade();
        Assert.Equal("Экономика", result);
    }

    [Fact]
    public void GetFacultyWithHighestAverageGrade_EmptyList_ReturnsEmptyString()
    {
        var emptyService = new StudentService(new List<Student>());
        var result = emptyService.GetFacultyWithHighestAverageGrade();
        Assert.Equal("", result);
    }
}