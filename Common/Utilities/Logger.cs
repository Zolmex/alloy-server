#region

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;

#endregion

namespace Common.Utilities;

// Ordered by severity, Logger.MinLevel depends on it
public enum LogLevel {
    Debug,
    Info,
    Warn,
    Error,
    Fatal
}

public class Logger : ILogger {
    private const int PADDING = 18;
    private const int LEVEL_PADDING = 7;
    private const int FLUSH_INTERVAL_MS = 1000;

    private static readonly string LogDir =
        $"{Directory.GetCurrentDirectory()}/logs/{Process.GetCurrentProcess().ProcessName}/";
    private static readonly LogLevel[] _levels = Enum.GetValues<LogLevel>(); // Values match their index
    private static readonly string[] _levelNames =
        Array.ConvertAll(_levels, level => level.ToString().ToUpper().PadRight(LEVEL_PADDING));

    private static readonly object _consoleLock = new();
    private static readonly object _fileLock = new();
    private static readonly StreamWriter[] _files = new StreamWriter[_levels.Length]; // Opened on first use
    private static readonly Timer _flushTimer;

    // Anything below this level is discarded
#if DEBUG
    public static volatile LogLevel MinLevel = LogLevel.Debug;
#else
    public static volatile LogLevel MinLevel = LogLevel.Info;
#endif

    private readonly string _loggerName;

    static Logger() {
        // Create directories for the log files if they don't exist
        foreach (var level in _levels)
            Directory.CreateDirectory(GetLevelDir(level));

        _flushTimer = new Timer(_ => FlushFiles(), null, FLUSH_INTERVAL_MS, FLUSH_INTERVAL_MS);
        AppDomain.CurrentDomain.ProcessExit += (_, _) => FlushFiles();
    }

    public Logger(Type type)
        : this(type.Name) { }

    public Logger(string name) {
        _loggerName = name;
    }

    public static bool IsEnabled(LogLevel level) {
        return level >= MinLevel;
    }

    public void Info(object obj, bool saveToFile = true) {
        Log(obj, LogLevel.Info, saveToFile, _loggerName);
    }

    public void Debug(object obj, bool saveToFile = false) {
        Log(obj, LogLevel.Debug, saveToFile, _loggerName);
    }

    // Picked by the compiler for interpolated strings, which don't get formatted at all when debug logs are disabled
    public void Debug(DebugLogHandler handler, bool saveToFile = false) {
        if (handler.Enabled)
            Log(handler.GetText(), LogLevel.Debug, saveToFile, _loggerName);
    }

    public void Warn(object obj, bool saveToFile = true) {
        Log(obj, LogLevel.Warn, saveToFile, _loggerName);
    }

    public void Error(object obj, bool saveToFile = true) {
        Log(obj, LogLevel.Error, saveToFile, _loggerName);
    }

    public void Fatal(object obj, bool saveToFile = true) {
        Log(obj, LogLevel.Fatal, saveToFile, _loggerName);
    }

    public static void Info(object obj, string loggerName = "Logger", bool saveToFile = false) {
        Log(obj, LogLevel.Info, saveToFile, loggerName);
    }

    public static void Debug(object obj, string loggerName = "Logger", bool saveToFile = false) {
        Log(obj, LogLevel.Debug, saveToFile, loggerName);
    }

    public static void Warn(object obj, string loggerName = "Logger", bool saveToFile = false) {
        Log(obj, LogLevel.Warn, saveToFile, loggerName);
    }

    public static void Error(object obj, string loggerName = "Logger", bool saveToFile = false) {
        Log(obj, LogLevel.Error, saveToFile, loggerName);
    }

    public static void Fatal(object obj, string loggerName = "Logger", bool saveToFile = false) {
        Log(obj, LogLevel.Fatal, saveToFile, loggerName);
    }

    public void Log(LogLevel level, object obj, bool saveToFile = false) {
        Log(obj, level, saveToFile, _loggerName);
    }

    private static void Log(object obj, LogLevel level, bool saveToFile, string loggerName) {
        if (!IsEnabled(level))
            return;

        const int maxLoggerLen = PADDING - 2;
        if (loggerName.Length > maxLoggerLen)
            loggerName = loggerName.Substring(0, maxLoggerLen - 3) + "...";

        var text = $"{DateTime.Now.TimeOfDay}  {_levelNames[(int)level]}{loggerName.PadRight(PADDING)}{obj}";

        using (TimedLock.Lock(_consoleLock)) {
            Console.BackgroundColor = GetBackColor(level);
            Console.ForegroundColor = GetForeColor(level);
            Console.WriteLine(text);
        }

        if (saveToFile)
            WriteToFile(text, level);
    }

    private static string GetLevelDir(LogLevel level) {
        return $"{LogDir}{level.ToString().ToLower()}";
    }

    private static void WriteToFile(string text, LogLevel level) {
        lock (_fileLock) {
            try {
                var file = _files[(int)level] ??= OpenFile(level);
                file.WriteLine(text);
                if (level >= LogLevel.Warn) // The process may be about to crash, don't leave these in the buffer
                    file.Flush();
            }
            catch (IOException) { } // Logging can't take the server down
        }
    }

    private static StreamWriter OpenFile(LogLevel level) {
        var dir = GetLevelDir(level);
        try {
            return OpenFile($"{dir}/log.txt");
        }
        catch (IOException) { // In use by another process with the same name
            return OpenFile($"{dir}/log-{Environment.ProcessId}.txt");
        }
    }

    private static StreamWriter OpenFile(string path) {
        return new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read));
    }

    private static void FlushFiles() {
        lock (_fileLock) {
            foreach (var file in _files) {
                try {
                    file?.Flush();
                }
                catch (IOException) { }
            }
        }
    }

    private static ConsoleColor GetBackColor(LogLevel level) {
        switch (level) {
            case LogLevel.Info:
            case LogLevel.Debug:
            case LogLevel.Warn:
            case LogLevel.Fatal:
                return ConsoleColor.Black;
            case LogLevel.Error:
                return ConsoleColor.Red;
            default:
                throw new ArgumentException($"Invalid LogLevel '{level}'");
        }
    }

    private static ConsoleColor GetForeColor(LogLevel level) {
        switch (level) {
            case LogLevel.Info:
                return ConsoleColor.Gray;
            case LogLevel.Debug:
                return ConsoleColor.DarkGray;
            case LogLevel.Warn:
                return ConsoleColor.Yellow;
            case LogLevel.Error:
                return ConsoleColor.White;
            case LogLevel.Fatal:
                return ConsoleColor.White;
            default:
                throw new ArgumentException($"Invalid LogLevel '{level}'");
        }
    }
}

[InterpolatedStringHandler]
public ref struct DebugLogHandler {
    public readonly bool Enabled;

    private DefaultInterpolatedStringHandler _text;

    public DebugLogHandler(int literalLength, int formattedCount, out bool enabled) {
        Enabled = enabled = Logger.IsEnabled(LogLevel.Debug);
        _text = enabled ? new DefaultInterpolatedStringHandler(literalLength, formattedCount) : default;
    }

    public void AppendLiteral(string value) {
        _text.AppendLiteral(value);
    }

    public void AppendFormatted<T>(T value) {
        _text.AppendFormatted(value);
    }

    public void AppendFormatted<T>(T value, string format) {
        _text.AppendFormatted(value, format);
    }

    internal string GetText() {
        return _text.ToStringAndClear();
    }
}
