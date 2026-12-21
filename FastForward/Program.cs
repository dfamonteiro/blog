using Microsoft.Extensions.Logging;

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

    static void Main(string[] args)
    {
        //TODO: queue-based async runtime test
        TempMain().GetAwaiter().GetResult();
    }
}
