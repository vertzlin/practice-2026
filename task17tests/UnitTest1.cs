using task17;
using Xunit;
using System;
using System.Threading;

namespace task17tests;

public class ServerThreadTests : IDisposable
{
    private ServerThread _server;
    private RoundRobinScheduler _scheduler;

    private ServerThread CreateServer()
    {
        _scheduler = new RoundRobinScheduler();
        _server = new ServerThread(_scheduler);
        return _server;
    }

    [Fact]
    public void EnqueueCommand_AddsToQueue()
    {
        using var server = CreateServer();
        var command = new EmptyCommand();

        // Проверяем, что команда добавляется без исключений
        var exception = Record.Exception(() => server.EnqueueCommand(command));
        
        Assert.Null(exception);
    }

    [Fact]
    public void EnqueueLongRunningCommand_AddsToScheduler()
    {
        using var server = CreateServer();
        var command = new LongRunningCommand();

        server.EnqueueCommand(command);

        Assert.Equal(1, server.SchedulerCount);
        Assert.Equal(0, server.QueueCount);
    }

    [Fact]
    public void LongRunningCommand_ExecutesInSteps()
    {
        using var server = CreateServer();
        var command = new LongRunningCommand(totalSteps: 5);

        server.EnqueueCommand(command);

        // Ждём выполнения всех шагов
        Thread.Sleep(500);

        Assert.True(command.IsCompleted);
        Assert.Equal(0, server.SchedulerCount);
    }

    [Fact]
    public void RoundRobinScheduler_RotatesThroughCommands()
    {
        var scheduler = new RoundRobinScheduler();
        var cmd1 = new LongRunningCommand(totalSteps: 3);
        var cmd2 = new LongRunningCommand(totalSteps: 3);

        scheduler.Add(cmd1);
        scheduler.Add(cmd2);

        for (int i = 0; i < 6; i++)
        {
            var selected = scheduler.Select();
            selected.Execute();
        }

        Assert.True(cmd1.IsCompleted);
        Assert.True(cmd2.IsCompleted);
    }

    [Fact]
    public void SoftStop_WaitsForSchedulerCommands()
    {
        using var server = CreateServer();
        var command = new LongRunningCommand(totalSteps: 5);

        server.EnqueueCommand(command);

        server.RequestSoftStop();
        server.Join();

        Assert.False(server.IsRunning);
        Assert.True(command.IsCompleted);
    }

    [Fact]
    public void HardStop_StopsImmediately()
    {
        using var server = CreateServer();
        var command = new LongRunningCommand(totalSteps: 10);

        server.EnqueueCommand(command);

        Thread.Sleep(100);
        server.RequestHardStop();
        server.Join();

        Assert.False(server.IsRunning);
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
    public void EnqueueCommand_AfterHardStop_ThrowsException()
    {
        using var server = CreateServer();
        server.RequestHardStop();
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
    public void Scheduler_RemoveCompleted_RemovesFinishedCommands()
    {
        var scheduler = new RoundRobinScheduler();
        var cmd1 = new LongRunningCommand(totalSteps: 1);
        var cmd2 = new LongRunningCommand(totalSteps: 3);

        scheduler.Add(cmd1);
        scheduler.Add(cmd2);

        var selected1 = scheduler.Select();
        selected1.Execute();

        scheduler.RemoveCompleted();

        Assert.Equal(1, scheduler.Count);
    }

    public void Dispose()
    {
        _server?.Dispose();
    }
}
