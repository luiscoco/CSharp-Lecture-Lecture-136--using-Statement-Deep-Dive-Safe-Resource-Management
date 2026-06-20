using UsingStatementLab.Diagnostics;
using UsingStatementLab.Models;
using UsingStatementLab.Services;

namespace UsingStatementLab.Tests;

[TestClass]
public sealed class UsingStatementLabTests
{
    [TestMethod]
    public void FakeResource_ThrowsObjectDisposedException_AfterDispose()
    {
        // Arrange
        var resource = new FakeResource();

        // Act
        resource.Dispose();

        // Assert
        AssertThrows<ObjectDisposedException>(resource.Use);
    }

    [TestMethod]
    public void FakeResource_Dispose_CanBeCalledMoreThanOnceSafely()
    {
        // Arrange
        var resource = new FakeResource();

        // Act
        resource.Dispose();
        resource.Dispose();

        // Assert
        Assert.IsTrue(resource.IsDisposed);
        Assert.AreEqual(1, resource.DisposeCallCount);
    }

    [TestMethod]
    public void ReportExportSession_Throws_AfterDisposal()
    {
        // Arrange
        var session = new ReportExportSession();
        session.WriteLine("Before disposal");

        // Act
        session.Dispose();

        // Assert
        AssertThrows<ObjectDisposedException>(() => session.WriteLine("After disposal"));
    }

    [TestMethod]
    public void Using_DisposesResource_WhenExceptionOccurs()
    {
        // Arrange
        var resource = new FakeResource();

        // Act
        try
        {
            using (resource)
            {
                throw new InvalidOperationException("Controlled test exception.");
            }
        }
        catch (InvalidOperationException)
        {
        }

        // Assert
        Assert.IsTrue(resource.IsDisposed);
    }

    [TestMethod]
    public void NamedResources_Dispose_InReverseOrderOfCreation()
    {
        // Arrange
        var events = new List<string>();

        // Act
        {
            using var first = new NamedResource("First", events.Add);
            using var second = new NamedResource("Second", events.Add);
            using var third = new NamedResource("Third", events.Add);
        }

        // Assert
        CollectionAssert.AreEqual(
            new[] { "Disposed Third", "Disposed Second", "Disposed First" },
            events.Where(e => e.StartsWith("Disposed", StringComparison.Ordinal)).ToArray());
    }

    [TestMethod]
    public void SubscriberSession_Unsubscribes_WhenDisposed()
    {
        // Arrange
        var publisher = new Publisher();
        var session = new SubscriberSession(publisher);

        // Act
        publisher.Publish("Message 1");
        session.Dispose();
        publisher.Publish("Message 2");

        // Assert
        CollectionAssert.AreEqual(new[] { "Message 1" }, session.ReceivedMessages.ToArray());
    }

    [TestMethod]
    public void HeartbeatSession_DisposesTimerSafely()
    {
        // Arrange
        var heartbeat = new HeartbeatSession();

        // Act
        heartbeat.Dispose();
        heartbeat.Dispose();

        // Assert
        Assert.IsTrue(heartbeat.IsDisposed);
    }

    [TestMethod]
    public async Task AsyncResource_DisposeAsync_CanBeCalledSafely()
    {
        // Arrange
        var resource = new AsyncResource();

        // Act
        await resource.DisposeAsync();
        await resource.DisposeAsync();

        // Assert
        Assert.IsTrue(resource.IsDisposed);
        AssertThrows<ObjectDisposedException>(resource.Use);
    }

    [TestMethod]
    public void CsvExport_CreatesExpectedFileContent()
    {
        // Arrange
        var filePath = Path.Combine(Path.GetTempPath(), $"csv-export-test-{Guid.NewGuid():N}.csv");
        var products = new List<Product>
        {
            new(1, "Keyboard", "Accessories", 49.99m),
            new(2, "Monitor", "Displays", 249.50m)
        };

        // Act
        CsvProductService.ExportProductsToCsv(filePath, products);

        // Assert
        CollectionAssert.AreEqual(
            new[]
            {
                "Id,Name,Category,Price",
                "1,Keyboard,Accessories,49.99",
                "2,Monitor,Displays,249.50"
            },
            File.ReadAllLines(filePath));
    }

    [TestMethod]
    public void CsvImport_ReturnsExpectedProducts()
    {
        // Arrange
        var filePath = Path.Combine(Path.GetTempPath(), $"csv-import-test-{Guid.NewGuid():N}.csv");
        File.WriteAllLines(filePath,
        [
            "Id,Name,Category,Price",
            "1,Keyboard,Accessories,49.99",
            "2,Monitor,Displays,249.50"
        ]);

        // Act
        var products = CsvProductService.ImportProductsFromCsv(filePath);

        // Assert
        CollectionAssert.AreEqual(
            new List<Product>
            {
                new(1, "Keyboard", "Accessories", 49.99m),
                new(2, "Monitor", "Displays", 249.50m)
            },
            products);
    }

    [TestMethod]
    public void StreamOwnership_WithoutLeaveOpen_ClosesUnderlyingStream()
    {
        // Act
        var streamWasClosed = StreamOwnershipExamples.WriterWithoutLeaveOpenClosesStream();

        // Assert
        Assert.IsTrue(streamWasClosed);
    }

    [TestMethod]
    public void StreamOwnership_WithLeaveOpen_KeepsUnderlyingStreamUsable()
    {
        // Act
        var text = StreamOwnershipExamples.WriterWithLeaveOpenKeepsStreamUsable();

        // Assert
        Assert.AreEqual("Still open.", text);
    }

    [TestMethod]
    public void RefactoredReadFileGood_ReturnsExpectedContent()
    {
        // Arrange
        var filePath = Path.Combine(Path.GetTempPath(), $"reader-test-{Guid.NewGuid():N}.txt");
        File.WriteAllText(filePath, "Expected content");

        // Act
        var content = RefactorFileReader.ReadFileGood(filePath);

        // Assert
        Assert.AreEqual("Expected content", content);
    }

    private static TException AssertThrows<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException ex)
        {
            return ex;
        }

        Assert.Fail($"Expected exception of type {typeof(TException).Name}.");
        throw new InvalidOperationException("The assertion should have failed before this point.");
    }
}
