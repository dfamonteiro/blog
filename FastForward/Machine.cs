using Handover;
using Microsoft.Extensions.Logging;

namespace FastForward;

class Machine
{
    private readonly ILogger logger;
    public string Name { get; }
    public ZeroQueue<Panel> Input { get; }
    public ZeroQueue<Panel> Output { get; }

    public Machine(string name, ZeroQueue<Panel> input, ZeroQueue<Panel> output, ILogger logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(logger);
        Name = name;
        Input = input;
        Output = output;
        this.logger = logger;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        using var scope = logger.BeginScope("Machine {MachineName}", Name);
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var received = await Input.TryReceiveAsync(Timeout.InfiniteTimeSpan, cancellationToken);
            if (!received.Success || received.Entity is null)
                throw new InvalidOperationException("Failed to receive a panel.");
            logger.LogInformation("Received panel {PanelName}", received.Entity.Name);

            if (!await Output.TrySendAsync(received.Entity, Timeout.InfiniteTimeSpan, cancellationToken))
                throw new InvalidOperationException("Failed to send a panel.");
            logger.LogInformation("Sent panel {PanelName}", received.Entity.Name);
        }
    }
}
