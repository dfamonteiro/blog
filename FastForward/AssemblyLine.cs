using Handover;

namespace FastForward;

class AssemblyLine
{
    private readonly Machine[] machines;
    public Loader Loader { get; }
    public Unloader Unloader { get; }

    public AssemblyLine(params string[] machineNames)
    {
        ArgumentNullException.ThrowIfNull(machineNames);
        ArgumentOutOfRangeException.ThrowIfZero(machineNames.Length);

        var queues = Enumerable.Range(0, machineNames.Length + 1)
            .Select(_ => new ZeroQueue<int>())
            .ToArray();
        machines = Enumerable.Range(0, machineNames.Length)
            .Select(i => new Machine(machineNames[i], queues[i], queues[i + 1]))
            .ToArray();
        Loader = new Loader(queues[0]);
        Unloader = new Unloader(queues[^1]);
    }

    public Task RunAsync(CancellationToken cancellationToken)
    {
        return Task.WhenAll(machines.Select(machine => machine.RunAsync(cancellationToken))
            .Append(Loader.RunAsync(cancellationToken))
            .Append(Unloader.RunAsync(cancellationToken)));
    }
}
