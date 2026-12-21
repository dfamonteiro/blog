using System.Threading.Channels;

namespace FastForward;

class Unloader : LineEquipment
{
    private readonly Channel<Panel> buffer = Channel.CreateBounded<Panel>(16);

    public Unloader(string name)
        : base(name)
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
            await buffer.Writer.WriteAsync(received.Entity!, cancellationToken);
        }
    }
}
