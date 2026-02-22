using System;
using System.Collections.Generic;
using System.IO;

public sealed class AppConfig
{
    private static AppConfig _instance;
    private static readonly object _syncLock = new object();

    private readonly Dictionary<string, string> _values = new();

    private AppConfig() { }

    public static AppConfig Instance
    {
        get
        {
            lock (_syncLock)
            {
                if (_instance == null)
                    _instance = new AppConfig();
                return _instance;
            }
        }
    }

    public void SetValue(string key, string value)
    {
        _values[key] = value;
    }

    public string GetValue(string key)
    {
        if (_values.TryGetValue(key, out var val))
            return val;

        throw new KeyNotFoundException($"Key '{key}' not found in configuration.");
    }

    public void Save(string filePath)
    {
        using var writer = new StreamWriter(filePath);
        foreach (var kvp in _values)
        {
            writer.WriteLine($"{kvp.Key}={kvp.Value}");
        }
    }

    public void Load(string filePath)
    {
        if (!File.Exists(filePath)) return;

        foreach (var line in File.ReadAllLines(filePath))
        {
            var parts = line.Split('=', 2);
            if (parts.Length == 2)
                _values[parts[0]] = parts[1];
        }
    }
}