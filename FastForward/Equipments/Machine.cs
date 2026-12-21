using Microsoft.Extensions.Logging;

namespace FastForward;

class Machine : LineEquipment
{
    public Machine(string name)
        : base(name)
    {
    }

    public override async Task RunAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var received = await Input!.TryReceiveAsync(Timeout.InfiniteTimeSpan, cancellationToken);
            Panel panel = received.Entity!;
            Logger.LogInformation("Received panel {PanelName}", panel.Name);

            await Output!.TrySendAsync(panel, Timeout.InfiniteTimeSpan, cancellationToken);
            Logger.LogInformation("Sent panel {PanelName}", panel.Name);
        }
    }
}
