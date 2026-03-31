namespace MultiAppSuite.Core.ATM;

public sealed class OperationLogger
{
    private readonly string _filePath;

    public OperationLogger(string filePath)
    {
        _filePath = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
    }

    public void Log(string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}";
        File.AppendAllText(_filePath, line);
    }
}
