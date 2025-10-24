using System.Text.Json;

public class AppSettingsService
{
    private readonly string _filePath;
    private AppSettingsModel _cache; // in-memory cache

    public AppSettingsService(string filePath)
    {
        _filePath = filePath;
        _cache = LoadFromFile(); // baca file hanya sekali saat init
    }

    // Properti untuk akses cache
    public AppSettingsModel Settings => _cache;

    // Load dari cache (bukan file)
    public AppSettingsModel LoadSettings()
    {
        return _cache;
    }

    // Internal: load dari file hanya saat init
    private AppSettingsModel LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return new AppSettingsModel();

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<AppSettingsModel>(json) ?? new AppSettingsModel();
    }

    // Update cache + tulis file
    public bool TryUpdateSettings(string newJson, out string error)
    {
        try
        {
            var newSettings = JsonSerializer.Deserialize<AppSettingsModel>(newJson);
            if (newSettings == null)
            {
                error = "JSON tidak sesuai model AppSettings.";
                return false;
            }

            // update cache
            _cache = newSettings;

            // tulis ke file
            File.WriteAllText(_filePath, JsonSerializer.Serialize(newSettings, new JsonSerializerOptions { WriteIndented = true }));

            error = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            error = $"Gagal memperbarui: {ex.Message}";
            return false;
        }
    }

    // Ambil JSON dari cache
    public string GetJson()
    {
        return JsonSerializer.Serialize(_cache, new JsonSerializerOptions { WriteIndented = true });
    }
}
