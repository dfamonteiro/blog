using Handover;

namespace FastForward;

class Machine
{
    public string Name { get; }
    public ZeroQueue<int> Input { get; }
    public ZeroQueue<int> Output { get; }

    public Machine(string name, ZeroQueue<int> input, ZeroQueue<int> output)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        Input = input;
        Output = output;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var received = await Input.TryReceiveAsync(Timeout.InfiniteTimeSpan, cancellationToken);
            if (!received.Success)
                throw new InvalidOperationException("Failed to receive a panel.");

            if (!await Output.TrySendAsync(received.Entity, Timeout.InfiniteTimeSpan, cancellationToken))
                throw new InvalidOperationException("Failed to send a panel.");
        }
    }
}
