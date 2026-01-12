using System.Text.Json;

namespace MiniDataManager.Data;

public class DataStore<T>
{
    private List<T> items = new();
    private readonly string filePath;

    public DataStore(string filePath)
    {
        this.filePath = filePath;
        Load();
    }

    public void Add(T item)
    {
        items.Add(item);
        Save();
    }

    public void Remove(T item)
    {
        items.Remove(item);
        Save();
    }

    public List<T> GetAll() => items;

    private void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fel vid sparande: {ex.Message}");
        }
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(filePath)) return;

            var json = File.ReadAllText(filePath);
            items = JsonSerializer.Deserialize<List<T>>(json) ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fel vid inläsning av fil: {ex.Message}");
            items = new();
        }
    }
}

