using System;
using PluginLib;

namespace PluginA;

[PluginLoad]
public class PluginACommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("PluginA: Выполнение команды A (без зависимостей)");
    }
}