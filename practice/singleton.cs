using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

public enum Severity
{
    Info = 0,
    Warn = 1,
    Error = 2
}

public class LoggerSettings
{
    public string FilePath { get; set; } = "application.log";
    public Severity MinLevel { get; set; } = Severity.Info;
    public bool WriteToConsole { get; set; } = true;
    public long MaxSizeBytes { get; set; } = 50_000;
}

public sealed class AppLogger
{
    private static readonly Lazy<AppLogger> instance =
        new Lazy<AppLogger>(() => new AppLogger(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static AppLogger Instance => instance.Value;

    private readonly object syncLock = new object();
    private LoggerSettings settings = new LoggerSettings();
    private string settingsFile = "logger_settings.json";

    private AppLogger()
    {
        LoadSettings(settingsFile);
    }

    public void LoadSettings(string path)
    {
        settingsFile = path;

        if (!File.Exists(path))
        {
            SaveSettings(path);
            return;
        }

        try
        {
            var json = File.ReadAllText(path);
            var loaded = JsonSerializer.Deserialize<LoggerSettings>(json);
            if (loaded != null) settings = loaded;
        }
        catch
        {
        }
    }

    public void SaveSettings(string path)
    {
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    public void SetLevel(Severity level)
    {
        settings.MinLevel = level;
        SaveSettings(settingsFile);
    }

    public void Write(string message, Severity level)
    {
        if (level < settings.MinLevel) return;

        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";

        lock (syncLock)
        {
            RotateLogIfNeeded();
            File.AppendAllText(settings.FilePath, entry + Environment.NewLine);
        }

        if (settings.WriteToConsole)
        {
            Console.WriteLine(entry);
        }
    }

    private void RotateLogIfNeeded()
    {
        try
        {
            if (!File.Exists(settings.FilePath)) return;

            var info = new FileInfo(settings.FilePath);
            if (info.Length < settings.MaxSizeBytes) return;

            string dir = Path.GetDirectoryName(settings.FilePath) ?? "";
            string name = Path.GetFileNameWithoutExtension(settings.FilePath);
            string ext = Path.GetExtension(settings.FilePath);
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            string rotated = Path.Combine(dir, $"{name}_{timestamp}{ext}");
            File.Move(settings.FilePath, rotated);
        }
        catch
        {
        }
    }
}

public class LogInspector
{
    private readonly string logFile;

    public LogInspector(string path)
    {
        logFile = path;
    }

    public List<string> ReadAll()
    {
        if (!File.Exists(logFile)) return new List<string>();
        return new List<string>(File.ReadAllLines(logFile));
    }

    public List<string> FilterBySeverity(Severity minSeverity)
    {
        var allLines = ReadAll();
        var result = new List<string>();

        foreach (var line in allLines)
        {
            if (line.Contains("[Error]") && minSeverity <= Severity.Error) result.Add(line);
            else if (line.Contains("[Warn]") && minSeverity <= Severity.Warn) result.Add(line);
            else if (line.Contains("[Info]") && minSeverity <= Severity.Info) result.Add(line);
        }

        return result;
    }
}

public class Program_LoggerExample
{
    public static void Main()
    {
        var logger = AppLogger.Instance;

        logger.SetLevel(Severity.Info);

        Console.WriteLine("== Multithreaded logging demo ==");
        var tasks = new List<Task>();

        for (int t = 1; t <= 5; t++)
        {
            int threadId = t;
            tasks.Add(Task.Run(() =>
            {
                for (int i = 1; i <= 20; i++)
                {
                    Severity sev = (i % 7 == 0) ? Severity.Error :
                                   (i % 3 == 0) ? Severity.Warn :
                                                  Severity.Info;

                    logger.Write($"Thread {threadId}: message {i}", sev);
                    Thread.Sleep(10);
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());

        Console.WriteLine();
        Console.WriteLine("== Display only ERROR logs ==");
        var inspector = new LogInspector("application.log");
        var errors = inspector.FilterBySeverity(Severity.Error);

        foreach (var line in errors)
            Console.WriteLine(line);

        Console.WriteLine("== Finished ==");
    }
}