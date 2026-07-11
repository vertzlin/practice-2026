using System;
using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands;

public class FindFilesCommand : ICommand
{
    private readonly string _directoryPath;
    private readonly string _searchPattern;

    public FindFilesCommand(string directoryPath, string searchPattern)
    {
        if (string.IsNullOrEmpty(directoryPath))
            throw new ArgumentException("Путь к каталогу не может быть пустым", nameof(directoryPath));
        
        if (string.IsNullOrEmpty(searchPattern))
            throw new ArgumentException("Маска поиска не может быть пустой", nameof(searchPattern));

        _directoryPath = directoryPath;
        _searchPattern = searchPattern;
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
            var files = Directory.GetFiles(_directoryPath, _searchPattern, SearchOption.AllDirectories);
            
            Console.WriteLine($"Найдено {files.Length} файлов по маске '{_searchPattern}':");
            foreach (var file in files)
            {
                var fileInfo = new FileInfo(file);
                Console.WriteLine($"  - {fileInfo.Name} ({FormatFileSize(fileInfo.Length)})");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при поиске файлов: {ex.Message}");
        }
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