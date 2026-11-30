using IversTales.Core;
using UnityEngine;

/// <summary>
/// Runs <see cref="SettingsMigration"/> before the first scene loads, so settings
/// saved by older versions of the game (e.g. a brightness that now means
/// "almost black") never reach the options managers.
/// </summary>
public static class SettingsMigrationRunner
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Run()
    {
        if (!SettingsMigration.Migrate(PlayerPrefsSettingsStore.Instance)) return;
        PlayerPrefs.Save();
        Debug.Log($"[IversTales] Settings upgraded to version {SettingsMigration.CurrentVersion}: brightness and volumes reset to their defaults.");
    }
}
