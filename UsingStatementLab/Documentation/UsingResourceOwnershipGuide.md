# Resource Ownership Guide

Resource ownership means answering one question: who is responsible for calling `Dispose` or `DisposeAsync`?

`using` does not directly free managed memory. It calls `Dispose` at a predictable time so the object can release resources such as file handles, stream buffers, event subscriptions, timers, database connections, or native handles.

## Practical Examples

### 1. A method creates a StreamWriter and owns it

```csharp
static void WriteReport(string path)
{
    using var writer = new StreamWriter(path);
    writer.WriteLine("Report");
}
```

The method creates the writer, so the method owns it and should dispose it.

### 2. A method receives a Stream from the caller and does not own it

```csharp
static void WriteMessage(Stream destination)
{
    using var writer = new StreamWriter(destination, leaveOpen: true);
    writer.WriteLine("Message");
}
```

The caller supplied the stream. This method should not close it unless the contract says ownership is transferred.

### 3. A wrapper supports leaveOpen

```csharp
using var stream = new MemoryStream();
using (var writer = new StreamWriter(stream, leaveOpen: true))
{
    writer.WriteLine("Data");
}
```

`leaveOpen: true` means disposing the writer does not dispose the underlying stream.

### 4. A class creates a Timer and owns it

```csharp
public sealed class HeartbeatSession : IDisposable
{
    private readonly Timer _timer = new(_ => Console.WriteLine("Heartbeat"), null, TimeSpan.Zero, TimeSpan.FromSeconds(1));

    public void Dispose() => _timer.Dispose();
}
```

The class creates the timer, so the class owns and disposes it.

### 5. A class receives an injected HttpClient

```csharp
public sealed class ProductClient
{
    private readonly HttpClient _httpClient;

    public ProductClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
}
```

The class did not create the `HttpClient`, so it should not manually dispose it. In modern apps, `IHttpClientFactory` or the dependency injection container usually manages it.

## Decision Table

| Scenario | Who owns the resource? | Should this code dispose it? | Recommended pattern | Example |
| --- | --- | --- | --- | --- |
| Method creates a `StreamWriter` | The method | Yes | `using var` or `using (...)` | `using var writer = new StreamWriter(path);` |
| Method receives a `Stream` | Usually the caller | Usually no | Do not dispose, or use `leaveOpen: true` | `new StreamWriter(stream, leaveOpen: true)` |
| Class creates a `Timer` | The class | Yes | Implement `IDisposable` | `_timer.Dispose();` |
| Class receives an injected service | DI container | No | Let DI manage lifetime | Constructor-injected `HttpClient` |
| Wrapper stream should not close inner stream | Caller owns inner stream | Dispose wrapper only | `leaveOpen: true` | `StreamReader(stream, leaveOpen: true)` |

## Rules of Thumb

- Dispose resources you create and own.
- Do not dispose resources injected into your class unless ownership is explicit.
- Use `using` for short local lifetimes.
- Use `IDisposable` when your class owns disposable fields.
- Use `IAsyncDisposable` only when cleanup itself needs asynchronous work.
