using System;
using PluginLib;
using PluginB;

namespace PluginC;

[PluginLoad]
public class PluginCCommand : ICommand
{
    private readonly PluginBCommand _pluginB;

    public PluginCCommand(PluginBCommand pluginB)
    {
        _pluginB = pluginB ?? throw new ArgumentNullException(nameof(pluginB));
    }

    public void Execute()
    {
        Console.WriteLine("PluginC: Выполнение команды C (зависит от B)");
        _pluginB.Execute();
    }
}