namespace UsingStatementLab.Services;

public sealed class HeartbeatSession : IDisposable
{
    private readonly Timer _timer;
    private bool _disposed;

    public HeartbeatSession()
    {
        _timer = new Timer(_ => Console.WriteLine("Heartbeat"), null, TimeSpan.Zero, TimeSpan.FromMilliseconds(500));
    }

    public bool IsDisposed => _disposed;

    public void Dispose()
    {
        if (_disposed)
            return;

        _timer.Dispose();
        _disposed = true;
        Console.WriteLine("Heartbeat session disposed.");
    }
}
