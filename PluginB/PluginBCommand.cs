using System;
using PluginLib;
using PluginA;

namespace PluginB;

[PluginLoad]
public class PluginBCommand : ICommand
{
    private readonly PluginACommand _pluginA;

    public PluginBCommand(PluginACommand pluginA)
    {
        _pluginA = pluginA ?? throw new ArgumentNullException(nameof(pluginA));
    }

    public void Execute()
    {
        Console.WriteLine("PluginB: Выполнение команды B (зависит от A)");
        _pluginA.Execute();
    }
}