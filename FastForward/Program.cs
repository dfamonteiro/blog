using Microsoft.Extensions.Logging;

namespace FastForward;

class Program
{
    static async Task Main(string[] args)
    {
        using var loggerFactory = LoggerFactory.Create(builder =>
            builder.AddSimpleConsole(options => options.IncludeScopes = true));
        var logger = loggerFactory.CreateLogger<AssemblyLine>();
        var line = new AssemblyLine(logger, "Machine 1", "Machine 2", "Machine 3", "Machine 4");
        using var cancellation = new CancellationTokenSource();
        const int panelCount = 10;
        Task processing = line.RunAsync(cancellation.Token);
        for (int panel = 0; panel < panelCount; panel++)
        {
            await line.Loader.LoadAsync(new Panel($"Panel {panel}"));
        }

        for (int panel = 0; panel < panelCount; panel++)
        {
            if ((await line.Unloader.UnloadAsync()).Name != $"Panel {panel}")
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
}
