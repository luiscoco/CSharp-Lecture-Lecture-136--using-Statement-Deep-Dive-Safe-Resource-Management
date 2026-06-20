namespace UsingStatementLab.Services;

public sealed class Publisher
{
    public event EventHandler<string>? MessagePublished;

    public void Publish(string message)
    {
        Console.WriteLine($"Publisher sent: {message}");
        MessagePublished?.Invoke(this, message);
    }
}

public sealed class SubscriberSession : IDisposable
{
    private readonly Publisher _publisher;
    private readonly List<string> _receivedMessages = [];
    private bool _disposed;

    public SubscriberSession(Publisher publisher)
    {
        _publisher = publisher;
        _publisher.MessagePublished += OnMessagePublished;
    }

    public IReadOnlyList<string> ReceivedMessages => _receivedMessages;

    private void OnMessagePublished(object? sender, string message)
    {
        if (_disposed)
            return;

        _receivedMessages.Add(message);
        Console.WriteLine($"Subscriber received: {message}");
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _publisher.MessagePublished -= OnMessagePublished;
        _disposed = true;
        Console.WriteLine("Subscriber session disposed and unsubscribed.");
    }
}
