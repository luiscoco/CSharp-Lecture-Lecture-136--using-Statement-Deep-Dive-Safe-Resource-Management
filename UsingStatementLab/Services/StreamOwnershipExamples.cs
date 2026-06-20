using System.Text;

namespace UsingStatementLab.Services;

public static class StreamOwnershipExamples
{
    public static bool WriterWithoutLeaveOpenClosesStream()
    {
        var stream = new MemoryStream();

        using (var writer = new StreamWriter(stream))
        {
            writer.Write("Closed with writer.");
        }

        try
        {
            stream.WriteByte(1);
            return false;
        }
        catch (ObjectDisposedException)
        {
            return true;
        }
    }

    public static string WriterWithLeaveOpenKeepsStreamUsable()
    {
        using var stream = new MemoryStream();

        using (var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write("Still open.");
        }

        stream.Position = 0;
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        return reader.ReadToEnd();
    }
}
