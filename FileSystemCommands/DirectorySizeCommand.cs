using System;
using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands;

public class DirectorySizeCommand : ICommand
{
    private readonly string _directoryPath;

    public DirectorySizeCommand(string directoryPath)
    {
        if (string.IsNullOrEmpty(directoryPath))
            throw new ArgumentException("Путь к каталогу не может быть пустым", nameof(directoryPath));
        
        _directoryPath = directoryPath;
    }

    public void Execute()
    {
        if (!Directory.Exists(_directoryPath))
        {
            Console.WriteLine($"Каталог '{_directoryPath}' не существует.");
            return;
        }

        try
        {
            long totalSize = GetDirectorySize(_directoryPath);
            Console.WriteLine($"Размер каталога '{_directoryPath}': {FormatFileSize(totalSize)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при вычислении размера: {ex.Message}");
        }
    }

    private long GetDirectorySize(string path)
    {
        long size = 0;

        // Считаем размер всех файлов в каталоге
        var files = Directory.GetFiles(path);
        size += files.Sum(file => new FileInfo(file).Length);

        // Рекурсивно считаем размер подкаталогов
        var directories = Directory.GetDirectories(path);
        foreach (var dir in directories)
        {
            size += GetDirectorySize(dir);
        }

        return size;
    }

    private string FormatFileSize(long bytes)
    {
        string[] sizes = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len /= 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}