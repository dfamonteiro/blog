using System.Threading.Channels;

namespace FastForward;

class Loader : LineEquipment
{
    private readonly Channel<Panel> buffer = Channel.CreateBounded<Panel>(16);

    public Loader(string name)
        : base(name)
    {
    }

    public ValueTask LoadAsync(Panel panel, CancellationToken cancellationToken = default)
    {
        return buffer.Writer.WriteAsync(panel, cancellationToken);
    }

    public override async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            Panel panel = await buffer.Reader.ReadAsync(cancellationToken);
            await Output!.TrySendAsync(panel, Timeout.InfiniteTimeSpan, cancellationToken);
        }
    }
}
