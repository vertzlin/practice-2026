using System.Collections.Generic;
using System.Linq;

namespace task17;

public class RoundRobinScheduler : IScheduler
{
    private readonly List<ICommand> _commands = new List<ICommand>();
    private int _currentIndex = 0;

    public bool HasCommand()
    {
        lock (_commands)
        {
            return _commands.Any(c => c is not ILongRunningCommand || !((ILongRunningCommand)c).IsCompleted);
        }
    }

    public ICommand Select()
    {
        lock (_commands)
        {
            if (_commands.Count == 0)
                return null;

            int attempts = 0;
            while (attempts < _commands.Count)
            {
                var cmd = _commands[_currentIndex];
                _currentIndex = (_currentIndex + 1) % _commands.Count;

                if (cmd is ILongRunningCommand longCmd && longCmd.IsCompleted)
                {
                    attempts++;
                    continue;
                }

                return cmd;
            }

            return null;
        }
    }

    public void Add(ICommand cmd)
    {
        lock (_commands)
        {
            _commands.Add(cmd);
        }
    }

    public void RemoveCompleted()
    {
        lock (_commands)
        {
            _commands.RemoveAll(c => c is ILongRunningCommand longCmd && longCmd.IsCompleted);
        }
    }

    public int Count
    {
        get
        {
            lock (_commands)
            {
                return _commands.Count;
            }
        }
    }
}