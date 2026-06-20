using UsingStatementLab.Diagnostics;
using UsingStatementLab.Models;
using UsingStatementLab.Services;

namespace UsingStatementLab.Demos;

public static class BasicUsingStatementDemo
{
    public static void Run()
    {
        // FakeResource is the resource being managed. This method creates it, so this method owns it.
        // using ensures Dispose is called when control leaves the block after normal execution.
        using (var resource = new FakeResource())
        {
            resource.Use();
        }

        Console.WriteLine("Dispose has already been called.");
    }
}

public static class UsingExceptionSafetyDemo
{
    public static void Run()
    {
        try
        {
            // using compiles to a try/finally-like structure, so Dispose runs even when an exception occurs.
            using (var resource = new FakeResource())
            {
                resource.Use();
                Console.WriteLine("Throwing a controlled exception inside the using block.");
                throw new InvalidOperationException("Demo exception from inside the using block.");
            }
        }
        catch (InvalidOperationException ex)
        {
            // using does not swallow the exception. It propagates normally unless caught.
            Console.WriteLine($"Caught exception after Dispose ran: {ex.Message}");
        }
    }
}

public static class TryFinallyEquivalentDemo
{
    public static void Run()
    {
        Console.WriteLine("Version 1: using statement");
        using (var resource = new FakeResource())
        {
            resource.Use();
        }

        Console.WriteLine();
        Console.WriteLine("Version 2: manual try/finally");
        FakeResource? manualResource = null;

        try
        {
            manualResource = new FakeResource();
            manualResource.Use();
        }
        finally
        {
            // finally ensures cleanup happens, but using is shorter and less error-prone.
            manualResource?.Dispose();
        }
    }
}

public static class UsingDeclarationDemo
{
    public static void Run()
    {
        // A using declaration avoids an extra indentation block and disposes at the end of this method.
        using var resource = new FakeResource();
        resource.Use();

        Console.WriteLine("The resource will be disposed at the end of the current scope.");
        Console.WriteLine();
        InnerScopeDemo();
    }

    private static void InnerScopeDemo()
    {
        Console.WriteLine("Entering inner scope.");

        using var resource = new FakeResource();
        resource.Use();

        Console.WriteLine("Leaving inner scope. Dispose runs after this line.");
    }
}

public static class UsingStatementVsDeclarationDemo
{
    public static void Run()
    {
        Console.WriteLine("using statement: short, visually obvious lifetime");
        using (var resource = new FakeResource())
        {
            resource.Use();
        }

        Console.WriteLine();
        Console.WriteLine("using declaration: lifetime extends to the end of the current scope");
        using var declaredResource = new FakeResource();
        declaredResource.Use();

        Console.WriteLine("The declared resource will be disposed when Run returns.");
    }
}

public static class DisposalOrderDemo
{
    public static void Run()
    {
        // Multiple using declarations are disposed in reverse order of creation.
        using var first = new NamedResource("First");
        using var second = new NamedResource("Second");
        using var third = new NamedResource("Third");

        Console.WriteLine("The method is about to exit. Disposal order will be Third, Second, First.");
    }
}

public static class NestedUsingBlocksDemo
{
    public static void Run()
    {
        // Nested blocks make ownership and lifetime explicit when one resource depends on another.
        using (var outer = new NamedResource("Outer"))
        {
            using (var inner = new NamedResource("Inner"))
            {
                Console.WriteLine("Using inner and outer resources.");
            }

            Console.WriteLine("Inner resource has already been disposed.");
        }
    }
}

public static class MultipleResourcesOneUsingDemo
{
    public static void Run()
    {
        // Stacked using statements avoid excessive nesting when resources share the same lifetime.
        using (var first = new NamedResource("First"))
        using (var second = new NamedResource("Second"))
        {
            Console.WriteLine("Using both resources.");
        }
    }
}

public static class FileWriteUsingDemo
{
    public static void Run()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"using-write-{Guid.NewGuid():N}.txt");

        // StreamWriter implements IDisposable. Dispose flushes buffered text and closes the file handle.
        using (var writer = new StreamWriter(filePath))
        {
            writer.WriteLine("Hello from using statement.");
            writer.WriteLine("This file will be closed automatically.");
        }

        Console.WriteLine(File.ReadAllText(filePath));
        Console.WriteLine($"Temporary file: {filePath}");
    }
}

public static class FileReadUsingDemo
{
    public static void Run()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"using-read-{Guid.NewGuid():N}.txt");
        File.WriteAllLines(filePath, ["First line", "Second line"]);

        // StreamReader implements IDisposable. using closes the file even if reading fails.
        using (var reader = new StreamReader(filePath))
        {
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                Console.WriteLine(line);
            }
        }

        Console.WriteLine($"Temporary file: {filePath}");
    }
}

public static class StreamOwnershipLeaveOpenDemo
{
    public static void Run()
    {
        Console.WriteLine("Scenario 1: StreamWriter owns and closes the MemoryStream by default.");
        var closed = StreamOwnershipExamples.WriterWithoutLeaveOpenClosesStream();
        Console.WriteLine($"MemoryStream closed after writer disposal: {closed}");

        Console.WriteLine();
        Console.WriteLine("Scenario 2: leaveOpen: true keeps the MemoryStream usable after writer disposal.");
        var text = StreamOwnershipExamples.WriterWithLeaveOpenKeepsStreamUsable();
        Console.WriteLine($"Read from still-open MemoryStream: {text}");
    }
}

public static class CustomDisposableServiceDemo
{
    public static void Run()
    {
        // ReportExportSession owns disposable fields, so it disposes them in its own Dispose method.
        using var session = new ReportExportSession();
        session.WriteLine("Revenue report");

        Console.WriteLine("The report session will be disposed when Run returns.");
    }
}

public static class ObjectDisposedExceptionDemo
{
    public static void Run()
    {
        var session = new ReportExportSession();
        session.WriteLine("Revenue report");
        session.Dispose();

        try
        {
            session.WriteLine("This write happens after disposal.");
        }
        catch (ObjectDisposedException ex)
        {
            Console.WriteLine($"Friendly message: {ex.ObjectName} cannot be used after Dispose.");
        }
    }
}

public static class RefactorManualCleanupToUsingDemo
{
    public static void Run()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"using-refactor-{Guid.NewGuid():N}.txt");
        File.WriteAllText(filePath, "Refactoring manual cleanup into using.");

        Console.WriteLine("Bad version works only if no exception occurs before Dispose:");
        Console.WriteLine(RefactorFileReader.ReadFileBad(filePath));

        Console.WriteLine();
        Console.WriteLine("Good version uses using, so cleanup happens in a finally block:");
        Console.WriteLine(RefactorFileReader.ReadFileGood(filePath));
    }
}

public static class EventSubscriptionUsingDemo
{
    public static void Run()
    {
        var publisher = new Publisher();

        // The session owns the subscription and removes it in Dispose.
        using (var session = new SubscriberSession(publisher))
        {
            publisher.Publish("Message 1");
            Console.WriteLine($"Messages received while subscribed: {session.ReceivedMessages.Count}");
        }

        publisher.Publish("Message 2 after disposal");
        Console.WriteLine("No subscriber output should appear for Message 2.");
    }
}

public static class TimerUsingDemo
{
    public static async Task RunAsync()
    {
        // Timer implements IDisposable. Dispose stops callbacks and releases timer resources.
        using (var heartbeat = new HeartbeatSession())
        {
            await Task.Delay(1500);
            Console.WriteLine("Leaving the using scope now.");
        }

        Console.WriteLine("The timer has been disposed.");
    }
}

public static class AwaitUsingDemo
{
    public static async Task RunAsync()
    {
        // await using calls DisposeAsync and awaits asynchronous cleanup.
        await using var resource = new AsyncResource();
        resource.Use();

        Console.WriteLine("DisposeAsync will be awaited when RunAsync returns.");
    }
}

public static class UsingVsAwaitUsingDemo
{
    public static async Task RunAsync()
    {
        // using calls Dispose for synchronous cleanup.
        using var resource = new FakeResource();
        resource.Use();

        // await using calls DisposeAsync for asynchronous cleanup. Do not block with .Wait() or .Result.
        await using var asyncResource = new AsyncResource();
        asyncResource.Use();

        Console.WriteLine("Both resources will be cleaned up at the end of this async method.");
    }
}

public static class UsingDirectiveVsStatementDemo
{
    public static void Run()
    {
        Console.WriteLine("using directive imports a namespace, for example: using System.Text;");

        // using statement controls the lifetime of an IDisposable resource.
        using (var resource = new FakeResource())
        {
            resource.Use();
        }

        // using declaration also controls resource lifetime, but disposal happens at the end of the scope.
        using var declaredResource = new FakeResource();
        declaredResource.Use();

        Console.WriteLine("The same keyword is used for namespace imports and deterministic cleanup.");
    }
}

public static class UsingAntiPatternsDemo
{
    public static void Run()
    {
        var examples = new[]
        {
            ("1. Missing using", "Bad: var writer = new StreamWriter(path);", "Good: using var writer = new StreamWriter(path);"),
            ("2. Manual Dispose without try/finally", "Bad: reader.ReadToEnd(); reader.Dispose();", "Good: using var reader = new StreamReader(path);"),
            ("3. Returning a disposed stream", "Bad: using var stream = new MemoryStream(); return stream;", "Good: return a byte[] or transfer ownership clearly."),
            ("4. Disposing injected services", "Bad: using (_httpClient) { ... }", "Good: let the DI container or IHttpClientFactory own it."),
            ("5. Too broad a using declaration", "Bad: create a file writer at the top of a long method.", "Good: use a using statement around the small write block."),
            ("6. Excessive nested using blocks", "Bad: deeply nested resource code.", "Good: stack using statements or use declarations when lifetimes match."),
            ("7. Forgetting await using", "Bad: using var resource = new AsyncResource();", "Good: await using var resource = new AsyncResource();"),
            ("8. Blocking on DisposeAsync", "Bad: resource.DisposeAsync().AsTask().Wait();", "Good: await resource.DisposeAsync();"),
            ("9. Confusing directive and statement", "Bad: using System.Text around object lifetime.", "Good: use directives for namespaces and statements for resources."),
            ("10. Ignoring ownership", "Bad: disposing a stream passed in by the caller.", "Good: dispose only resources your code creates or explicitly owns.")
        };

        foreach (var (title, bad, good) in examples)
        {
            Console.WriteLine(title);
            Console.WriteLine($"  {bad}");
            Console.WriteLine($"  {good}");
            Console.WriteLine();
        }
    }
}

public static class SafeCsvExportDemo
{
    public static void Run()
    {
        var products = new List<Product>
        {
            new(1, "Keyboard", "Accessories", 49.99m),
            new(2, "Monitor", "Displays", 249.50m),
            new(3, "Laptop", "Computers", 1299.00m)
        };

        var filePath = Path.Combine(Path.GetTempPath(), $"products-{Guid.NewGuid():N}.csv");
        CsvProductService.ExportProductsToCsv(filePath, products);

        Console.WriteLine(File.ReadAllText(filePath));
        Console.WriteLine($"Exported CSV file: {filePath}");
    }
}

public static class SafeCsvImportDemo
{
    public static void Run()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"products-import-{Guid.NewGuid():N}.csv");
        File.WriteAllLines(filePath,
        [
            "Id,Name,Category,Price",
            "1,Keyboard,Accessories,49.99",
            "2,Monitor,Displays,249.50"
        ]);

        var products = CsvProductService.ImportProductsFromCsv(filePath);

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Id}: {product.Name} ({product.Category}) - {product.Price:C}");
        }
    }
}
