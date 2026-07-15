using task17;
using Xunit;
using System;
using System.Threading;
using System.Collections.Generic;

namespace task17tests;

public class ServerThreadTests : IDisposable
{
    private ServerThread? _server;

    private ServerThread CreateServer()
    {
        _server = new ServerThread();
        return _server;
    }

    [Fact]
    public void EnqueueCommand_NullCommand_ThrowsException()
    {
        using var server = CreateServer();

        Assert.Throws<ArgumentNullException>(() => server.EnqueueCommand(null!));
    }

    [Fact]
    public void RequestSoftStop_StopsThreadAfterQueueEmpties()
    {
        using var server = CreateServer();
        var command1 = new EmptyCommand();
        var command2 = new EmptyCommand();

        server.EnqueueCommand(command1);
        server.EnqueueCommand(command2);
        server.RequestSoftStop();
        server.Join();

        Assert.False(server.IsRunning);
        Assert.True(server.IsSoftStopRequested);
        Assert.Equal(0, server.QueueCount);
    }

    [Fact]
    public void RequestHardStop_StopsThreadImmediately()
    {
        using var server = CreateServer();
        var command1 = new EmptyCommand();
        var command2 = new EmptyCommand();

        server.EnqueueCommand(command1);
        server.EnqueueCommand(command2);
        server.RequestHardStop();
        server.Join();

        Assert.False(server.IsRunning);
        Assert.True(server.IsHardStopRequested);
    }

    [Fact]
    public void RequestHardStop_StopsEvenWithPendingCommands()
    {
        using var server = CreateServer();
        var command = new DelayedCommand(1000);

        server.EnqueueCommand(command);
        Thread.Sleep(50);
        server.RequestHardStop();
        server.Join();

        Assert.False(server.IsRunning);
        Assert.True(server.IsHardStopRequested);
    }

    [Fact]
    public void RequestSoftStop_AfterHardStop_ThrowsException()
    {
        using var server = CreateServer();
        server.RequestHardStop();
        server.Join();

        Assert.Throws<InvalidOperationException>(() => server.RequestSoftStop());
    }

    [Fact]
    public void RequestHardStop_AfterSoftStop_ThrowsException()
    {
        using var server = CreateServer();
        server.RequestSoftStop();
        server.Join();

        Assert.Throws<InvalidOperationException>(() => server.RequestHardStop());
    }

    [Fact]
    public void EnqueueCommand_AfterSoftStop_ThrowsException()
    {
        using var server = CreateServer();
        server.RequestSoftStop();
        server.Join();

        Assert.Throws<InvalidOperationException>(() => server.EnqueueCommand(new EmptyCommand()));
    }

    [Fact]
    public void ExceptionInCommand_IsHandled()
    {
        using var server = CreateServer();
        var command = new ExceptionCommand();

        server.EnqueueCommand(command);
        Thread.Sleep(100);
        Assert.True(server.IsRunning);
    }

    [Fact]
    public void MultipleThreads_CanEnqueueCommands()
    {
        using var server = CreateServer();
        var threads = new List<Thread>();
        int commandsPerThread = 10;
        int threadCount = 10;
        var barrier = new Barrier(threadCount + 1);
        int completedCount = 0;

        for (int i = 0; i < threadCount; i++)
        {
            var t = new Thread(() =>
            {
                for (int j = 0; j < commandsPerThread; j++)
                {
                    server.EnqueueCommand(new EmptyCommand());
                    Interlocked.Increment(ref completedCount);
                }
                barrier.SignalAndWait();
            });
            threads.Add(t);
            t.Start();
        }

        barrier.SignalAndWait();
        
        foreach (var t in threads)
            t.Join();

        Thread.Sleep(200);
        
        Assert.Equal(threadCount * commandsPerThread, completedCount);
        Assert.Equal(0, server.QueueCount);
    }

    [Fact]
    public void SoftStop_AllowsPendingCommandsToComplete()
    {
        using var server = CreateServer();
        var command = new DelayedCommand(50);

        server.EnqueueCommand(command);
        server.RequestSoftStop();
        server.Join();

        Assert.False(server.IsRunning);
    }

    public void Dispose()
    {
        _server?.Dispose();
    }
}