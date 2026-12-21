using Handover;

namespace FastForward;

abstract class LineEquipment
{
    public string Name { get; }
    public ZeroQueue<Panel>? Input { get; }
    public ZeroQueue<Panel>? Output { get; }

    protected LineEquipment(string name, ZeroQueue<Panel>? input, ZeroQueue<Panel>? output)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Input = input;
        Output = output;
    }

    public abstract Task RunAsync(CancellationToken cancellationToken);
}
