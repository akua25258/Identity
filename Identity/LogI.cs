namespace Identity;

public static class LogI
{
    // private static string? info;
    public static string? error;
    // private static string? debug;
    
    // public static void Info(string text) => info += text;
    // public static void Debug(string text) => debug += text;

    public static void Error(string text)
    {
        if (error != null) error += "\n";
        error += "ERROR: " + text;
        BepInEx.Logging.Logger.CreateLogSource("Identity").LogError(text);
    }
}