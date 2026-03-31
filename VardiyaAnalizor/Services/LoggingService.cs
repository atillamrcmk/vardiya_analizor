using System.Collections.ObjectModel;

namespace VardiyaAnalizor.Services;

public sealed class LoggingService
{
    public ObservableCollection<string> Lines { get; } = new();

    public void Info(string message) => Add("Bilgi", message);

    public void Warn(string message) => Add("Uyarı", message);

    public void Error(string message) => Add("Hata", message);

    public void Clear() => Lines.Clear();

    private void Add(string level, string message)
    {
        var line = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} [{level}] {message}";
        Lines.Add(line);
    }
}

