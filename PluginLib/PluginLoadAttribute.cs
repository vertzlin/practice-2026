using System;

namespace PluginLib;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class PluginLoadAttribute : Attribute
{
    public PluginLoadAttribute()
    {
    }
}