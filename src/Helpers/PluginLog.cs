namespace Loupedeck.KeypadGamesPlugin
{
    using System;

    /// <summary>Static access to the plugin log file.</summary>
    internal static class PluginLog
    {
        private static PluginLogFile _file;

        public static void Init(PluginLogFile file)
        {
            file.CheckNullArgument(nameof(file));
            _file = file;
        }

        public static void Verbose(String text) => _file?.Verbose(text);

        public static void Info(String text) => _file?.Info(text);

        public static void Warning(String text) => _file?.Warning(text);

        public static void Error(Exception ex, String text) => _file?.Error(ex, text);
    }
}
