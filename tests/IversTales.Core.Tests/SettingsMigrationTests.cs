using IversTales.Core;
using Xunit;

namespace IversTales.Core.Tests
{
    public class SettingsMigrationTests
    {
        [Fact]
        public void OldBrightnessAndVolumes_AreReset_OtherSettingsAreKept()
        {
            var store = new InMemorySettingsStore();
            store.SetFloat(GraphicsSettingsLogic.BrightnessKey, 0f);   // old meaning: no darkening
            store.SetFloat(VolumeSettings.KeyFor(VolumeChannel.Music), 0f); // old first-run value in dB
            store.SetInt(GraphicsSettingsLogic.FieldOfViewKey, 100);

            Assert.True(SettingsMigration.Migrate(store));

            Assert.False(store.HasKey(GraphicsSettingsLogic.BrightnessKey));
            Assert.Equal(VolumeSettings.DefaultVolume, new VolumeSettings(store).Get(VolumeChannel.Music));
            Assert.Equal(100, store.GetInt(GraphicsSettingsLogic.FieldOfViewKey, 0));
            Assert.Equal(SettingsMigration.CurrentVersion, store.GetInt(SettingsMigration.VersionKey, 0));
        }

        [Fact]
        public void ResetBrightness_NoLongerDarkensTheScreen()
        {
            var store = new InMemorySettingsStore();
            store.SetFloat(GraphicsSettingsLogic.BrightnessKey, 0f);
            SettingsMigration.Migrate(store);

            const float sliderMax = 0.9f;
            float brightness = store.GetFloat(GraphicsSettingsLogic.BrightnessKey, sliderMax);
            Assert.Equal(0f, GraphicsSettingsLogic.OverlayAlphaForBrightness(brightness, 0f, sliderMax), 3);
        }

        [Fact]
        public void SettingsSavedByThisVersion_AreNotTouched()
        {
            var store = new InMemorySettingsStore();
            SettingsMigration.Migrate(store);
            store.SetFloat(GraphicsSettingsLogic.BrightnessKey, 0.4f);

            Assert.False(SettingsMigration.Migrate(store));
            Assert.Equal(0.4f, store.GetFloat(GraphicsSettingsLogic.BrightnessKey, 0f));
        }

        [Fact]
        public void ResetKeys_CoverBrightnessAndTheFiveVolumes()
        {
            Assert.Equal(6, SettingsMigration.KeysResetInVersion2.Count);
            Assert.Contains(GraphicsSettingsLogic.BrightnessKey, SettingsMigration.KeysResetInVersion2);
        }
    }
}
