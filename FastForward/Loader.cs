using Handover;
using System.Threading.Channels;

namespace FastForward;

class Loader
{
    private readonly ZeroQueue<Panel> output;
    private readonly Channel<Panel> buffer = Channel.CreateBounded<Panel>(16);

    public Loader(ZeroQueue<Panel> output)
    {
        this.output = output;
    }

    public ValueTask LoadAsync(Panel panel, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(panel);
        return buffer.Writer.WriteAsync(panel, cancellationToken);
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            Panel panel = await buffer.Reader.ReadAsync(cancellationToken);
            await output.TrySendAsync(panel, Timeout.InfiniteTimeSpan, cancellationToken);
        }
    }
}
