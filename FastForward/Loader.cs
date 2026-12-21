using Handover;
using System.Threading.Channels;

namespace FastForward;

class Loader
{
    private readonly ZeroQueue<int> output;
    private readonly Channel<int> buffer = Channel.CreateBounded<int>(16);

    public Loader(ZeroQueue<int> output)
    {
        this.output = output;
    }

    public ValueTask LoadAsync(int panel, CancellationToken cancellationToken = default)
    {
        return buffer.Writer.WriteAsync(panel, cancellationToken);
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            int panel = await buffer.Reader.ReadAsync(cancellationToken);
            await output.TrySendAsync(panel, Timeout.InfiniteTimeSpan, cancellationToken);
        }
    }
}
