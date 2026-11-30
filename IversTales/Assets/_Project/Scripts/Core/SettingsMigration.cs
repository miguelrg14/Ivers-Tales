using System.Collections.Generic;
using System.Linq;

namespace IversTales.Core
{
    /// <summary>
    /// Upgrades the settings saved by older versions of the game.
    /// The original game (and the itch.io build) used the same PlayerPrefs keys with
    /// a different meaning: "brightness" stored the opacity of the black overlay
    /// (0 = no darkening), and the volume keys could hold decibels instead of the
    /// slider value. Read with the current meaning, an old "brightness" of 0 turns
    /// the screen almost black. Those keys are deleted once, so the defaults apply.
    /// </summary>
    public static class SettingsMigration
    {
        public const string VersionKey = "settingsVersion";

        /// <summary>Version 2: brightness is a brightness level, volumes are linear 0..1.</summary>
        public const int CurrentVersion = 2;

        /// <summary>Keys whose stored meaning changed in version 2.</summary>
        public static IReadOnlyList<string> KeysResetInVersion2 { get; } =
            new[] { GraphicsSettingsLogic.BrightnessKey }
                .Concat(VolumeSettings.Channels.Select(VolumeSettings.KeyFor))
                .ToArray();

        /// <summary>Applies the pending migrations. Returns true if anything was changed.</summary>
        public static bool Migrate(ISettingsStore store)
        {
            int version = store.GetInt(VersionKey, 1);
            if (version >= CurrentVersion) return false;

            foreach (string key in KeysResetInVersion2)
                store.DeleteKey(key);

            store.SetInt(VersionKey, CurrentVersion);
            return true;
        }
    }
}
