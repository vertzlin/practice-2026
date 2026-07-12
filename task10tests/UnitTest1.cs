using System;
using System.IO;
using System.Linq;
using System.Reflection;
using PluginA;
using PluginB;
using PluginC;
using PluginLib;
using Xunit;

namespace task10tests;

public class PluginTests
{
    [Fact]
    public void PluginA_ShouldHavePluginLoadAttribute()
    {
        var type = typeof(PluginACommand);
        var attr = type.GetCustomAttribute<PluginLoadAttribute>();
        Assert.NotNull(attr);
    }

    [Fact]
    public void PluginB_ShouldHavePluginLoadAttribute()
    {
        var type = typeof(PluginBCommand);
        var attr = type.GetCustomAttribute<PluginLoadAttribute>();
        Assert.NotNull(attr);
    }

    [Fact]
    public void PluginC_ShouldHavePluginLoadAttribute()
    {
        var type = typeof(PluginCCommand);
        var attr = type.GetCustomAttribute<PluginLoadAttribute>();
        Assert.NotNull(attr);
    }

    [Fact]
    public void PluginA_ImplementsICommand()
    {
        var type = typeof(PluginACommand);
        Assert.True(typeof(ICommand).IsAssignableFrom(type));
    }

    [Fact]
    public void PluginB_ImplementsICommand()
    {
        var type = typeof(PluginBCommand);
        Assert.True(typeof(ICommand).IsAssignableFrom(type));
    }

    [Fact]
    public void PluginC_ImplementsICommand()
    {
        var type = typeof(PluginCCommand);
        Assert.True(typeof(ICommand).IsAssignableFrom(type));
    }

    [Fact]
    public void PluginA_CanBeCreated()
    {
        var command = new PluginACommand();
        var exception = Record.Exception(() => command.Execute());
        Assert.Null(exception);
    }

    [Fact]
    public void PluginB_DependsOnPluginA()
    {
        var pluginA = new PluginACommand();
        var pluginB = new PluginBCommand(pluginA);
        var exception = Record.Exception(() => pluginB.Execute());
        Assert.Null(exception);
    }

    [Fact]
    public void PluginC_DependsOnPluginB()
    {
        var pluginA = new PluginACommand();
        var pluginB = new PluginBCommand(pluginA);
        var pluginC = new PluginCCommand(pluginB);
        var exception = Record.Exception(() => pluginC.Execute());
        Assert.Null(exception);
    }
}