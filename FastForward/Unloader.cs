using Handover;
using System.Threading.Channels;

namespace FastForward;

class Unloader : LineEquipment
{
    private readonly Channel<Panel> buffer = Channel.CreateBounded<Panel>(16);

    public Unloader(string name, ZeroQueue<Panel> input)
        : base(name, input ?? throw new ArgumentNullException(nameof(input)), null)
    {
    }

    public ValueTask<Panel> UnloadAsync(CancellationToken cancellationToken = default)
    {
        return buffer.Reader.ReadAsync(cancellationToken);
    }

    public override async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var received = await Input!.TryReceiveAsync(Timeout.InfiniteTimeSpan, cancellationToken);
            if (!received.Success || received.Entity is null)
                throw new InvalidOperationException("Failed to receive a panel.");

            await buffer.Writer.WriteAsync(received.Entity, cancellationToken);
        }
    }
}
