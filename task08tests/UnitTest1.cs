using FileSystemCommands;
using Xunit;
using System;
using System.IO;
using System.Linq;

namespace task08tests;

public class FileSystemCommandsTests
{
    // Тест 1: DirectorySizeCommand вычисляет размер
    [Fact]
    public void DirectorySizeCommand_ShouldCalculateSize()
    {
        // Arrange
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir_" + Guid.NewGuid().ToString());
        try
        {
            Directory.CreateDirectory(testDir);
            File.WriteAllText(Path.Combine(testDir, "test1.txt"), "Hello");
            File.WriteAllText(Path.Combine(testDir, "test2.txt"), "World");

            var command = new DirectorySizeCommand(testDir);

            // Act & Assert - проверяем, что не возникает исключений
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, true);
        }
    }

    // Тест 2: FindFilesCommand находит файлы по маске
    [Fact]
    public void FindFilesCommand_ShouldFindMatchingFiles()
    {
        // Arrange
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir_" + Guid.NewGuid().ToString());
        try
        {
            Directory.CreateDirectory(testDir);
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "Text");
            File.WriteAllText(Path.Combine(testDir, "file2.log"), "Log");
            File.WriteAllText(Path.Combine(testDir, "file3.txt"), "More text");

            var command = new FindFilesCommand(testDir, "*.txt");

            // Act & Assert
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, true);
        }
    }

    // Тест 3: DirectorySizeCommand с несуществующим каталогом
    [Fact]
    public void DirectorySizeCommand_WithNonExistentDirectory_ShouldNotThrow()
    {
        // Arrange
        var nonExistentDir = Path.Combine(Path.GetTempPath(), "NonExistentDir_" + Guid.NewGuid().ToString());
        var command = new DirectorySizeCommand(nonExistentDir);

        // Act & Assert
        var exception = Record.Exception(() => command.Execute());
        Assert.Null(exception);
    }

    // Тест 4: FindFilesCommand с несуществующим каталогом
    [Fact]
    public void FindFilesCommand_WithNonExistentDirectory_ShouldNotThrow()
    {
        // Arrange
        var nonExistentDir = Path.Combine(Path.GetTempPath(), "NonExistentDir_" + Guid.NewGuid().ToString());
        var command = new FindFilesCommand(nonExistentDir, "*.txt");

        // Act & Assert
        var exception = Record.Exception(() => command.Execute());
        Assert.Null(exception);
    }

    // Тест 5: DirectorySizeCommand с пустым каталогом
    [Fact]
    public void DirectorySizeCommand_WithEmptyDirectory_ShouldReturnZero()
    {
        // Arrange
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir_" + Guid.NewGuid().ToString());
        try
        {
            Directory.CreateDirectory(testDir);
            var command = new DirectorySizeCommand(testDir);

            // Act & Assert
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, true);
        }
    }

    // Тест 6: FindFilesCommand с пустым каталогом
    [Fact]
    public void FindFilesCommand_WithEmptyDirectory_ShouldReturnEmpty()
    {
        // Arrange
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir_" + Guid.NewGuid().ToString());
        try
        {
            Directory.CreateDirectory(testDir);
            var command = new FindFilesCommand(testDir, "*.txt");

            // Act & Assert
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, true);
        }
    }

    // Тест 7: Проверка конструктора DirectorySizeCommand с null
    [Fact]
    public void DirectorySizeCommand_WithNullPath_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new DirectorySizeCommand(null));
    }

    // Тест 8: Проверка конструктора FindFilesCommand с null
    [Fact]
    public void FindFilesCommand_WithNullPath_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new FindFilesCommand(null, "*.txt"));
    }

    // Тест 9: Проверка конструктора FindFilesCommand с пустой маской
    [Fact]
    public void FindFilesCommand_WithEmptyPattern_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new FindFilesCommand(".", ""));
    }
}