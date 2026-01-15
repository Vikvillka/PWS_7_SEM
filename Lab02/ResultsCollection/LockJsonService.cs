using System.Text.Json;

namespace BSTU.Results.Collection;

internal static class LockJsonService
{
    private static readonly object _lock = new();

    internal static List<ResultItem> ReadAll(string _path)
    {
        lock (_lock)
        {
            if (!File.Exists("results.json"))
            {
                return [];
            }
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<ResultItem>>(json) ?? [];
        }
    }

    internal static void WriteAll(string _path, List<ResultItem> items)
    {
        lock (_lock)
        {
            JsonSerializerOptions options = new() { WriteIndented = true };
            var json = JsonSerializer.Serialize(items, options);
            File.WriteAllText(_path, json);
        }
    }
}

