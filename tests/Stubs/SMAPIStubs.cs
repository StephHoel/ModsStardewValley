namespace StardewModdingAPI;

public enum SButton
{
    G,
    H
}

public enum LogLevel
{
    Trace,
    Warn
}

public interface IMonitor
{
    void Log(string message, LogLevel level);
}
