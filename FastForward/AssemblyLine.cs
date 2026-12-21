using Handover;
using Microsoft.Extensions.Logging;

namespace FastForward;

class AssemblyLine
{
    private readonly LineEquipment[] components;
    public AssemblyLine(ILogger logger, LineEquipment[] components)
    {
        this.components = components;
        foreach (var component in components)
            component.Logger = logger;

        for (int i = 0; i < components.Length - 1; i++)
        {
            var queue = new ZeroQueue<Panel>();
            components[i].Output = queue;
            components[i + 1].Input = queue;
        }
    }

    public Task RunAsync(CancellationToken cancellationToken)
    {
        return Task.WhenAll(components.Select(component => component.InternalRunAsync(cancellationToken)));
    }

    public T GetLineEquipment<T>(string name) where T : LineEquipment
    {
        return components.OfType<T>().First(component => component.Name == name);
    }
}
