# using and Dependency Injection Lifetime Awareness

Dependency injection changes ownership. If the container creates a service, the container usually owns that service and disposes it at the correct time.

## 1. Do not dispose injected services manually unless you created them

Bad:

```csharp
public sealed class ReportsController
{
    private readonly ReportService _service;

    public void Run()
    {
        using (_service)
        {
            _service.Export();
        }
    }
}
```

Good:

```csharp
public void Run()
{
    _service.Export();
}
```

## 2. The DI container usually owns services it creates

If a service is registered in DI, let the container handle disposal.

## 3. Scoped services are disposed by the scope

In a web request, scoped services are usually disposed when the request scope ends.

## 4. Singleton services are disposed when the container shuts down

Singletons live for the application lifetime and are disposed when the service provider is disposed.

## 5. Transient disposables created by the container

Disposable transient services can be tricky because the container may track them until the scope ends. Prefer scoped services for disposable dependencies with meaningful lifetime.

## 6. HttpClient

In modern .NET apps, prefer `IHttpClientFactory`. Do not manually dispose an injected `HttpClient` unless your code explicitly created and owns it.

## 7. using is appropriate for local resources you own

Good:

```csharp
public void Export(string path)
{
    using var writer = new StreamWriter(path);
    writer.WriteLine("Report");
}
```

This method creates the writer, so it owns and disposes it.
