namespace UsingStatementLab.Services;

public static class RefactorFileReader
{
    public static string ReadFileBad(string path)
    {
        var reader = new StreamReader(path);
        var content = reader.ReadToEnd();
        reader.Dispose();
        return content;
    }

    public static string ReadFileGood(string path)
    {
        using var reader = new StreamReader(path);
        return reader.ReadToEnd();
    }
}
