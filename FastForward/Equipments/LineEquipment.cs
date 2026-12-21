using Handover;
using Microsoft.Extensions.Logging;

namespace FastForward;

abstract class LineEquipment
{
    public string Name { get; }
    protected internal ILogger Logger { get; set; } = null!;
    public ZeroQueue<Panel>? Input { get; internal set; }
    public ZeroQueue<Panel>? Output { get; internal set; }

    protected LineEquipment(string name)
    {
        Name = name;
    }

    public async Task InternalRunAsync(CancellationToken cancellationToken)
    {
        using var scope = Logger.BeginScope("Equipment {EquipmentName}", Name);
        await RunAsync(cancellationToken);
    }

    public abstract Task RunAsync(CancellationToken cancellationToken);
}
