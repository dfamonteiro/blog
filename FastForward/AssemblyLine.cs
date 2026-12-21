using Handover;
using Microsoft.Extensions.Logging;

namespace FastForward;

class AssemblyLine
{
    private readonly LineEquipment[] components;
    public Loader Loader { get; }
    public Unloader Unloader { get; }

    public AssemblyLine(ILogger logger, params string[] machineNames)
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(machineNames);
        ArgumentOutOfRangeException.ThrowIfZero(machineNames.Length);

        var queues = Enumerable.Range(0, machineNames.Length + 1)
            .Select(_ => new ZeroQueue<Panel>())
            .ToArray();
        var machines = Enumerable.Range(0, machineNames.Length)
            .Select(i => new Machine(machineNames[i], queues[i], queues[i + 1], logger))
            .ToArray();
        Loader = new Loader("Loader", queues[0]);
        Unloader = new Unloader("Unloader", queues[^1]);
        components = new LineEquipment[] { Loader }.Concat(machines).Append(Unloader).ToArray();
    }

    public Task RunAsync(CancellationToken cancellationToken)
    {
        return Task.WhenAll(components.Select(component => component.RunAsync(cancellationToken)));
    }
}
