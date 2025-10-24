using System;
using Microsoft.Win32;

public class RegistryService
{
    private readonly string _subKey = @"SOFTWARE\MyApplication";

    /// <summary>
    /// Baca semua value dari HKEY_LOCAL_MACHINE\SOFTWARE\MyApplication
    /// Mengembalikan null jika key tidak ada.
    /// </summary>
    public RegistryValues? ReadMyApplicationKey()
    {
        try
        {
            // Buka base key LocalMachine (32/64-bit default view)
            using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var sub = baseKey.OpenSubKey(_subKey, writable: false);

            // Jika tidak ketemu coba RegistryView.Registry32 (beberapa machine)
            if (sub == null)
            {
                using var baseKey32 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
                using var sub32 = baseKey32.OpenSubKey(_subKey, writable: false);
                if (sub32 == null) return null;
                return ReadFromKey(sub32);
            }

            return ReadFromKey(sub);
        }
        catch (Exception ex)
        {
            // Jangan throw ke UI secara langsung — kembalikan null atau log.
            // Kamu bisa meng-extend untuk me-return detail error jika perlu.
            return null;
        }
    }

    private RegistryValues ReadFromKey(RegistryKey key)
    {
        string? db = key.GetValue("Database") as string;
        string? server = key.GetValue("Server") as string;
        string? username = key.GetValue("Username") as string;
        string? password = key.GetValue("Password") as string;
        string? asal = key.GetValue("Asal") as string;

        return new RegistryValues
        {
            Database = db ?? string.Empty,
            Server = server ?? string.Empty,
            Username = username ?? string.Empty,
            Password = password ?? string.Empty,
            Asal = asal ?? string.Empty
        };
    }
}

public class RegistryValues
{
    public string Database { get; set; } = string.Empty;
    public string Server { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Asal { get; set; } = string.Empty;
}
