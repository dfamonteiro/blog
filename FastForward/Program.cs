using Handover;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace FastForward;

class Program
{
    static async Task TempMain()
    {
        using var loggerFactory = LoggerFactory.Create(builder =>
            builder.AddSimpleConsole(options => options.IncludeScopes = true));
        var logger = loggerFactory.CreateLogger<AssemblyLine>();
        var line = new AssemblyLine(logger,
        [
            new Loader("Loader"),
            new Machine("Machine 1"),
            new Machine("Machine 2"),
            new Machine("Machine 3"),
            new Machine("Machine 4"),
            new Unloader("Unloader")
        ]);
        using var cancellation = new CancellationTokenSource();
        const int panelCount = 10;
        Task processing = line.RunAsync(cancellation.Token);
        for (int panel = 0; panel < panelCount; panel++)
        {
            await line.GetLineEquipment<Loader>("Loader").LoadAsync(new Panel($"Panel {panel}"));
        }

        for (int panel = 0; panel < panelCount; panel++)
        {
            if ((await line.GetLineEquipment<Unloader>("Unloader").UnloadAsync()).Name != $"Panel {panel}")
                throw new InvalidOperationException("Panels arrived out of order.");
        }

        cancellation.Cancel();
        try
        {
            await processing;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // Stopping the line is expected after the demonstration.
        }

        Console.WriteLine($"{panelCount} panels passed through all four machines.");
    }

    static async Task SimulateMachine(ZeroQueue<Panel> input, ZeroQueue<Panel> output)
    {
        Panel panel = await input.ReceiveAsync();
        Console.WriteLine($"Received panel {panel.Name}");

        await Task.Delay(TimeSpan.FromMilliseconds(500));

        await output.SendAsync(panel);
        Console.WriteLine($"Sent panel {panel.Name}");
    }

    static async Task SimulateLine()
    {
        var queue1 = new ZeroQueue<Panel>();
        var queue2 = new ZeroQueue<Panel>();
        var queue3 = new ZeroQueue<Panel>();
        
        Task<Panel> received = queue3.ReceiveAsync();
        await Task.WhenAll(
            queue1.SendAsync(new Panel("p1")),
            SimulateMachine(queue1, queue2),
            SimulateMachine(queue2, queue3),
            received
        );

        Console.WriteLine($"Line completed: {received.Result.Name}");
    }

    static void Main(string[] args)
    {
        new LoggingSynchronizationContext().Run(SimulateLine);
    }

}

class LoggingSynchronizationContext : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> queue = new();
    private readonly AutoResetEvent workAvailable = new(false);

    public override void Post(SendOrPostCallback callback, object? state)
    {
        queue.Enqueue((callback, state));
        workAvailable.Set();
    }

    public void Run(Func<Task> action)
    {
        SetSynchronizationContext(this);
        Task task = action();
        _ = task.ContinueWith(
            _ => workAvailable.Set(),
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default
        );

        while (!task.IsCompleted)
        {
            Console.WriteLine($"Pending continuations: {queue.Count}");
            if (queue.TryDequeue(out var work))
            {
                work.Callback(work.State);
            }
            else
            {
                workAvailable.WaitOne();
            }
        }

        task.GetAwaiter().GetResult();
    }
}
