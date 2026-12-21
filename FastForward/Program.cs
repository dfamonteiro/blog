namespace FastForward;

class Program
{
    static async Task Main(string[] args)
    {
        var line = new AssemblyLine("Machine 1", "Machine 2", "Machine 3", "Machine 4");
        using var cancellation = new CancellationTokenSource();
        const int panelCount = 10;
        Task processing = line.RunAsync(cancellation.Token);
        for (int panel = 0; panel < panelCount; panel++)
        {
            await line.Loader.LoadAsync(panel);
        }

        for (int panel = 0; panel < panelCount; panel++)
        {
            if (await line.Unloader.UnloadAsync() != panel)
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
