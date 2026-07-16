using System;
using System.Collections.Concurrent;
using System.Threading;

namespace task17;

public class ServerThread : IDisposable
{
    private readonly Thread _thread;
    private readonly BlockingCollection<ICommand> _commandQueue;
    private readonly IScheduler _scheduler;
    private volatile bool _isRunning;
    private volatile bool _softStopRequested;
    private volatile bool _hardStopRequested;
    private readonly object _lock = new object();
    private bool _disposed;

    public ServerThread(IScheduler scheduler)
    {
        _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
        _commandQueue = new BlockingCollection<ICommand>(new ConcurrentQueue<ICommand>());
        _isRunning = true;
        _softStopRequested = false;
        _hardStopRequested = false;

        _thread = new Thread(ProcessCommands);
        _thread.IsBackground = false;
        _thread.Start();
    }

    public void EnqueueCommand(ICommand command)
    {
        if (command == null)
            throw new ArgumentNullException(nameof(command));

        if (!_isRunning || _hardStopRequested || _disposed)
            throw new InvalidOperationException("Поток остановлен, команды не могут быть добавлены");

        if (command is ILongRunningCommand)
        {
            _scheduler.Add(command);
        }
        else
        {
            _commandQueue.Add(command);
        }
    }

    public void RequestSoftStop()
    {
        lock (_lock)
        {
            if (!_isRunning)
                throw new InvalidOperationException("Поток уже остановлен");

            if (_hardStopRequested)
                throw new InvalidOperationException("Невозможно выполнить мягкую остановку: уже запрошена жёсткая");

            _softStopRequested = true;
        }
    }

    public void RequestHardStop()
    {
        lock (_lock)
        {
            if (!_isRunning)
                throw new InvalidOperationException("Поток уже остановлен");

            _hardStopRequested = true;
        }
    }

    public void Join()
    {
        if (_thread != null && _thread.IsAlive)
            _thread.Join();
    }

    private void ProcessCommands()
    {
        while (!_disposed)
        {
            if (_hardStopRequested)
            {
                _isRunning = false;
                break;
            }

            if (_softStopRequested && _commandQueue.Count == 0 && !_scheduler.HasCommand())
            {
                _isRunning = false;
                break;
            }

            ICommand command = null;

            if (_scheduler.HasCommand())
            {
                command = _scheduler.Select();
            }

            if (command == null)
            {
                try
                {
                    if (!_commandQueue.TryTake(out command, 50))
                    {
                        if (!_scheduler.HasCommand())
                        {
                            Thread.Sleep(10);
                        }
                        continue;
                    }
                }
                catch (ObjectDisposedException)
                {
                    _isRunning = false;
                    break;
                }
            }

            if (command != null)
            {
                try
                {
                    command.Execute();
                }
                catch (Exception ex)
                {
                    HandleException(command, ex);
                }
            }

            if (_scheduler is RoundRobinScheduler rrScheduler)
            {
                rrScheduler.RemoveCompleted();
            }
        }

        if (!_commandQueue.IsAddingCompleted)
        {
            _commandQueue.CompleteAdding();
            _commandQueue.Dispose();
        }
    }

    private void HandleException(ICommand command, Exception exception)
    {
        Console.WriteLine($"Ошибка при выполнении команды {command.GetType().Name}: {exception.Message}");
    }

    public bool IsRunning => _isRunning && !_disposed;
    public bool IsSoftStopRequested => _softStopRequested;
    public bool IsHardStopRequested => _hardStopRequested;
    
    public int QueueCount
    {
        get
        {
            try
            {
                return _commandQueue.Count;
            }
            catch (ObjectDisposedException)
            {
                return 0;
            }
        }
    }

    public int SchedulerCount
    {
        get
        {
            if (_scheduler is RoundRobinScheduler rrScheduler)
                return rrScheduler.Count;
            return 0;
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            _softStopRequested = true;
            
            try
            {
                _thread?.Join(200);
            }
            catch (ThreadStateException) { }
            catch (ThreadInterruptedException) { }
            
            try
            {
                if (!_commandQueue.IsAddingCompleted)
                {
                    _commandQueue.CompleteAdding();
                    _commandQueue.Dispose();
                }
            }
            catch (ObjectDisposedException) { }
        }
    }
}