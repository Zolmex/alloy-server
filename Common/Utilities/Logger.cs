#region

using System;
using System.Collections.Concurrent;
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
    private const int MAX_QUEUED_LINES = 100_000; // Only gets there if the console or the disk are stuck
    private const int FLUSH_TIMEOUT_MS = 2000;

    private static readonly string LogDir =
        $"{Directory.GetCurrentDirectory()}/logs/{Process.GetCurrentProcess().ProcessName}/";
    private static readonly LogLevel[] _levels = Enum.GetValues<LogLevel>(); // Values match their index
    private static readonly string[] _levelNames =
        Array.ConvertAll(_levels, level => level.ToString().ToUpper().PadRight(LEVEL_PADDING));

    // Writing can take a long time when the console or the disk are busy, so a separate thread does it. The other ones only
    // add lines to the queue
    private static readonly BlockingCollection<LogLine> _queue = new(MAX_QUEUED_LINES);
    private static long _queuedLines;
    private static long _writtenLines;
    private static int _skippedLines; // The queue was full

    private static readonly StreamWriter[] _files = new StreamWriter[_levels.Length]; // Opened on first use

    // Anything below this level is discarded
#if DEBUG
    public static volatile LogLevel MinLevel = LogLevel.Debug;
#else
    public static volatile LogLevel MinLevel = LogLevel.Info;
#endif

    private readonly record struct LogLine(string Text, LogLevel Level, bool SaveToFile);

    private readonly string _loggerName;

    static Logger() {
        // Create directories for the log files if they don't exist
        foreach (var level in _levels)
            Directory.CreateDirectory(GetLevelDir(level));

        new Thread(WriteLines) { Name = "Logger", IsBackground = true }.Start();
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Flush();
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

        Interlocked.Increment(ref _queuedLines); // Before adding it, see Flush
        if (!_queue.TryAdd(new LogLine(text, level, saveToFile))) {
            Interlocked.Decrement(ref _queuedLines);
            Interlocked.Increment(ref _skippedLines);
        }

        if (level == LogLevel.Fatal) // The process is about to crash
            Flush();
    }

    // Waits until everything that was logged before this is written. Gives up after some time, so it can't get stuck
    public static void Flush() {
        var target = Interlocked.Read(ref _queuedLines);
        SpinWait.SpinUntil(() => Interlocked.Read(ref _writtenLines) >= target, FLUSH_TIMEOUT_MS);
    }

    private static void WriteLines() {
        while (true) {
            var count = 0;
            var line = _queue.Take();
            do {
                WriteLine(line);
                count++;
            } while (count < MAX_QUEUED_LINES && _queue.TryTake(out line));

            var skipped = Interlocked.Exchange(ref _skippedLines, 0);
            if (skipped != 0)
                WriteLine(new LogLine($"{DateTime.Now.TimeOfDay}  Skipped {skipped} lines, there were too many to write", LogLevel.Warn, true));

            FlushFiles();
            Interlocked.Add(ref _writtenLines, count);
        }
    }

    private static void WriteLine(LogLine line) {
        try {
            Console.BackgroundColor = GetBackColor(line.Level);
            Console.ForegroundColor = GetForeColor(line.Level);
            Console.WriteLine(line.Text);
        }
        catch (IOException) { } // Logging can't take the server down

        if (line.SaveToFile)
            WriteToFile(line.Text, line.Level);
    }

    private static string GetLevelDir(LogLevel level) {
        return $"{LogDir}{level.ToString().ToLower()}";
    }

    private static void WriteToFile(string text, LogLevel level) {
        try {
            var file = _files[(int)level] ??= OpenFile(level);
            file.WriteLine(text);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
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
        foreach (var file in _files) {
            try {
                file?.Flush();
            }
            catch (IOException) { }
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
