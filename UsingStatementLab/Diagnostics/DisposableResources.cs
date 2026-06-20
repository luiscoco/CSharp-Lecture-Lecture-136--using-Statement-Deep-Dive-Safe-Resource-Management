namespace UsingStatementLab.Diagnostics;

public sealed class FakeResource : IDisposable
{
    private bool _disposed;

    public bool IsDisposed => _disposed;
    public int DisposeCallCount { get; private set; }

    public void Use()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(FakeResource));

        Console.WriteLine("Using fake resource.");
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        Console.WriteLine("Disposing fake resource.");
        _disposed = true;
        DisposeCallCount++;
    }
}

public sealed class NamedResource : IDisposable
{
    private readonly Action<string>? _log;
    private bool _disposed;

    public NamedResource(string name, Action<string>? log = null)
    {
        Name = name;
        _log = log;
        Write($"Created {Name}");
    }

    public string Name { get; }

    public void Dispose()
    {
        if (_disposed)
            return;

        Write($"Disposed {Name}");
        _disposed = true;
    }

    private void Write(string message)
    {
        if (_log is null)
        {
            Console.WriteLine(message);
            return;
        }

        _log(message);
    }
}

public sealed class AsyncResource : IAsyncDisposable
{
    private bool _disposed;

    public bool IsDisposed => _disposed;

    public void Use()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(AsyncResource));

        Console.WriteLine("Using async resource.");
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        await Task.Delay(200);
        Console.WriteLine("Async resource disposed.");
        _disposed = true;
    }
}
