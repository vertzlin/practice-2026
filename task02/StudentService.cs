using System;
using System.Collections.Generic;
using System.Linq;

namespace task02;

public class StudentService
{
    private readonly List<Student> _students;

    public StudentService(List<Student> students)
    {
        _students = students;
    }

    // 1. Студенты указанного факультета
    public IEnumerable<Student> GetStudentsByFaculty(string faculty)
    {
        return _students.Where(s => s.Faculty == faculty);
    }

    // 2. Студенты со средним баллом >= minAverageGrade
    public IEnumerable<Student> GetStudentsWithMinAverageGrade(double minAverageGrade)
    {
        return _students.Where(s => s.Grades.Count > 0 && s.Grades.Average() >= minAverageGrade);
    }

    // 3. Сортировка по имени
    public IEnumerable<Student> GetStudentsOrderedByName()
    {
        return _students.OrderBy(s => s.Name);
    }

    // 4. Группировка по факультету
    public ILookup<string, Student> GroupStudentsByFaculty()
    {
        return _students.ToLookup(s => s.Faculty);
    }

    // 5. Факультет с самым высоким средним баллом
    public string GetFacultyWithHighestAverageGrade()
    {
        if (_students.Count == 0)
            return string.Empty;

        var facultyAverages = _students
            .GroupBy(s => s.Faculty)
            .Select(g => new
            {
                FacultyName = g.Key,
                AvgGrade = g.Average(s => s.Grades.Count > 0 ? s.Grades.Average() : 0)
            });

        var best = facultyAverages.OrderByDescending(x => x.AvgGrade).First();
        return best.FacultyName;
    }
}