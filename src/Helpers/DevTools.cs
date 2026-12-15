#if DEBUG
namespace Loupedeck.KeypadGamesPlugin
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    /// <summary>Development helpers. Not compiled into Release builds.</summary>
    internal static class DevTools
    {
        /// <summary>
        /// If the file <c>&lt;project&gt;\dump-icons</c> exists, exports every tile as PNG into
        /// <c>&lt;project&gt;\icons</c>. The project path is embedded at build time because the
        /// plugin service loads the assembly from memory (its location is unknown).
        /// </summary>
        public static void ExportTilesIfRequested()
        {
            var root = typeof(DevTools).Assembly
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(a => a.Key == "ProjectDir")?.Value;
            if (root == null || !File.Exists(Path.Combine(root, "dump-icons")))
            {
                return;
            }

            try
            {
                TicTacToeTiles.ExportPreviews(Path.Combine(root, "icons"));
                PluginLog.Info("Tile previews exported.");
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Tile preview export failed");
            }
        }
    }
}
#endif
