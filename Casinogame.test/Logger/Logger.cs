public static class Logger
{
    private static string path = "Data/logs.txt";

    public static void Log(string message)
    {
        Directory.CreateDirectory("Data");

        string log = $"{DateTime.Now} - {message}";
        File.AppendAllText(path, log + Environment.NewLine);
    }
}