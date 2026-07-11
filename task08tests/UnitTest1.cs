using FileSystemCommands;
using Xunit;
using System;
using System.IO;

namespace task08tests;

public class FileSystemCommandsTests
{
    [Fact]
    public void DirectorySizeCommand_ShouldCalculateSize()
    {
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir_" + Guid.NewGuid().ToString());
        try
        {
            Directory.CreateDirectory(testDir);
            File.WriteAllText(Path.Combine(testDir, "test1.txt"), "Hello");
            File.WriteAllText(Path.Combine(testDir, "test2.txt"), "World");

            var command = new DirectorySizeCommand(testDir);
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, true);
        }
    }

    [Fact]
    public void FindFilesCommand_ShouldFindMatchingFiles()
    {
        var testDir = Path.Combine(Path.GetTempPath(), "TestDir_" + Guid.NewGuid().ToString());
        try
        {
            Directory.CreateDirectory(testDir);
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "Text");
            File.WriteAllText(Path.Combine(testDir, "file2.log"), "Log");

            var command = new FindFilesCommand(testDir, "*.txt");
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, true);
        }
    }

    [Fact]
    public void DirectorySizeCommand_WithNonExistentDirectory_ShouldNotThrow()
    {
        var nonExistent = Path.Combine(Path.GetTempPath(), "NonExistent_" + Guid.NewGuid().ToString());
        var command = new DirectorySizeCommand(nonExistent);
        var exception = Record.Exception(() => command.Execute());
        Assert.Null(exception);
    }

    [Fact]
    public void FindFilesCommand_WithNonExistentDirectory_ShouldNotThrow()
    {
        var nonExistent = Path.Combine(Path.GetTempPath(), "NonExistent_" + Guid.NewGuid().ToString());
        var command = new FindFilesCommand(nonExistent, "*.txt");
        var exception = Record.Exception(() => command.Execute());
        Assert.Null(exception);
    }

    [Fact]
    public void DirectorySizeCommand_WithNullPath_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new DirectorySizeCommand(null));
    }

    [Fact]
    public void FindFilesCommand_WithNullPath_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new FindFilesCommand(null, "*.txt"));
    }

    [Fact]
    public void FindFilesCommand_WithEmptyPattern_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new FindFilesCommand(".", ""));
    }
}