namespace UsingStatementLab.Services;

public sealed class ReportExportSession : IDisposable
{
    private readonly MemoryStream _buffer = new();
    private readonly StreamWriter _writer;
    private bool _disposed;

    public ReportExportSession()
    {
        _writer = new StreamWriter(_buffer);
    }

    public bool IsDisposed => _disposed;

    public void WriteLine(string text)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(ReportExportSession));

        _writer.WriteLine(text);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _writer.Dispose();
        _buffer.Dispose();
        _disposed = true;
    }
}
