using Handover;
using System.Threading.Channels;

namespace FastForward;

class Unloader
{
    private readonly ZeroQueue<Panel> input;
    private readonly Channel<Panel> buffer = Channel.CreateBounded<Panel>(16);

    public Unloader(ZeroQueue<Panel> input)
    {
        this.input = input;
    }

    public ValueTask<Panel> UnloadAsync(CancellationToken cancellationToken = default)
    {
        return buffer.Reader.ReadAsync(cancellationToken);
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var received = await input.TryReceiveAsync(Timeout.InfiniteTimeSpan, cancellationToken);
            if (!received.Success || received.Entity is null)
                throw new InvalidOperationException("Failed to receive a panel.");

            await buffer.Writer.WriteAsync(received.Entity, cancellationToken);
        }
    }
}
