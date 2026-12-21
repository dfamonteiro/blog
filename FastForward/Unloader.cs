using Handover;
using System.Threading.Channels;

namespace FastForward;

class Unloader
{
    private readonly ZeroQueue<int> input;
    private readonly Channel<int> buffer = Channel.CreateBounded<int>(16);

    public Unloader(ZeroQueue<int> input)
    {
        this.input = input;
    }

    public ValueTask<int> UnloadAsync(CancellationToken cancellationToken = default)
    {
        return buffer.Reader.ReadAsync(cancellationToken);
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var received = await input.TryReceiveAsync(Timeout.InfiniteTimeSpan, cancellationToken);
            if (!received.Success)
                throw new InvalidOperationException("Failed to receive a panel.");

            await buffer.Writer.WriteAsync(received.Entity, cancellationToken);
        }
    }
}
