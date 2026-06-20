namespace UsingStatementLab.Exercises;

public static class UsingStatementStudentChallenges
{
    public static void Run()
    {
        Console.WriteLine("Student challenges");
        Console.WriteLine("Implement these exercises in your own code before viewing the solutions.");
        Console.WriteLine();

        string[] challenges =
        [
            "1. A basic using statement with a custom IDisposable resource.",
            "2. A using declaration example.",
            "3. A manual try/finally cleanup example.",
            "4. A refactor from manual Dispose to using.",
            "5. A file writing example with StreamWriter.",
            "6. A file reading example with StreamReader.",
            "7. A multiple-resource using example.",
            "8. A disposal order example.",
            "9. A leaveOpen stream ownership example.",
            "10. An event subscription cleaned up with IDisposable and using.",
            "11. A timer cleaned up with IDisposable and using.",
            "12. An await using example with IAsyncDisposable.",
            "13. A using anti-pattern and corrected version.",
            "14. A CSV export using StreamWriter.",
            "15. A CSV import using StreamReader."
        ];

        foreach (var challenge in challenges)
        {
            Console.WriteLine(challenge);
        }
    }

    public static void ShowSolutions()
    {
        Console.WriteLine("Student challenge solutions");
        Console.WriteLine();
        Console.WriteLine("""
1. Basic using statement
using (var resource = new FakeResource())
{
    resource.Use();
}
// Dispose runs when the using block ends.

2. using declaration
using var resource = new FakeResource();
resource.Use();
// Dispose runs when the current scope ends.

3. Manual try/finally
FakeResource? resource = null;
try
{
    resource = new FakeResource();
    resource.Use();
}
finally
{
    resource?.Dispose();
}
// This is what using is designed to simplify.

4. Refactor manual Dispose
using var reader = new StreamReader(path);
return reader.ReadToEnd();
// Dispose still runs if ReadToEnd throws.

5. File writing
using var writer = new StreamWriter(path);
writer.WriteLine("Hello");
// StreamWriter is flushed and closed when disposed.

6. File reading
using var reader = new StreamReader(path);
var text = reader.ReadToEnd();
// The file handle is released after reading.

7. Multiple resources
using var first = new NamedResource("First");
using var second = new NamedResource("Second");
// second is disposed before first.

8. Disposal order
using var outer = new NamedResource("Outer");
using var inner = new NamedResource("Inner");
// Cleanup happens in reverse order: Inner, then Outer.

9. leaveOpen ownership
using var stream = new MemoryStream();
using (var writer = new StreamWriter(stream, leaveOpen: true))
{
    writer.Write("data");
}
stream.Position = 0;
// The stream is still usable because the writer did not own it.

10. Event subscription
using var subscription = new SubscriberSession(publisher);
publisher.Publish("Message");
// Dispose unsubscribes from the event.

11. Timer cleanup
using var heartbeat = new HeartbeatSession();
await Task.Delay(1500);
// Dispose stops the timer callbacks.

12. await using
await using var asyncResource = new AsyncResource();
asyncResource.Use();
// DisposeAsync is awaited at the end of the scope.

13. Anti-pattern
Bad: var writer = new StreamWriter(path);
Good: using var writer = new StreamWriter(path);
// The good version releases the file handle deterministically.

14. CSV export
using var writer = new StreamWriter(path);
writer.WriteLine("Id,Name,Category,Price");
// The export method owns and disposes the writer.

15. CSV import
using var reader = new StreamReader(path);
var header = reader.ReadLine();
// The import method owns and disposes the reader.
""");
    }
}
