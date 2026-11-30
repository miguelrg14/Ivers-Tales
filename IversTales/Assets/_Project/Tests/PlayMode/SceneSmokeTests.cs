using System.Collections;
using System.Collections.Generic;
using System.Linq;
using IversTales.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace IversTales.Tests
{
    /// <summary>
    /// End-to-end smoke test: loads every scene of the game and lets it run for
    /// two seconds. The Unity Test Framework fails the test on any error or
    /// exception logged meanwhile (plain Debug.Log messages are allowed).
    /// </summary>
    public class SceneSmokeTests
    {
        static readonly string[] Scenes = { GameScenes.MainMenu, GameScenes.Level1, GameScenes.Level2, GameScenes.Credits };

        [UnityTest]
        public IEnumerator Scene_LoadsAndRunsWithoutErrors([ValueSource(nameof(Scenes))] string scene)
        {
            LogAssert.ignoreFailingMessages = false; // errors and exceptions fail the test
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);

            // Let Awake/Start run and a couple of seconds of gameplay (the intro screens pause the game).
            float end = Time.realtimeSinceStartup + 2f;
            while (Time.realtimeSinceStartup < end)
                yield return null;

            Assert.AreEqual(scene, SceneManager.GetActiveScene().name, "The scene was unloaded while running.");
        }

        [UnityTest]
        public IEnumerator Options_AreRestoredAfterReloadingTheMenu()
        {
            PlayerPrefs.SetFloat(VolumeSettings.KeyFor(VolumeChannel.Master), 0.5f);
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu, LoadSceneMode.Single);
            yield return null;

            Assert.AreEqual(0.5f, AudioListener.volume, 0.001f);
            PlayerPrefs.DeleteKey(VolumeSettings.KeyFor(VolumeChannel.Master));
        }

        [UnityTest]
        public IEnumerator SceneReady_IsLoggedWhenTheSceneStarts()
        {
            // The browser smoke test (e2e/) waits for this exact message.
            LogAssert.Expect(LogType.Log, "[IversTales] Scene ready: " + GameScenes.MainMenu);
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu, LoadSceneMode.Single);
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator MainMenu_QuitButtonIsWiredSoTheBrowserBuildCanHideIt()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes.MainMenu, LoadSceneMode.Single);

            int quitButtons = 0;
            foreach (var button in Object.FindObjectsOfType<UnityEngine.UI.Button>(true))
            {
                for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                    if (button.onClick.GetPersistentMethodName(i) == "Quit") quitButtons++;
            }
            Assert.Greater(quitButtons, 0, "BrowserBuildAdjustments hides buttons whose OnClick calls Quit.");
        }

        [TearDown]
        public void RestoreTimeScale() => Time.timeScale = 1f;

        [UnityTest]
        public IEnumerator SceneFadeIn_FinishesEvenWhenTheGameIsPaused([ValueSource(nameof(Scenes))] string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);

            // The level intro screens pause the game right after loading; the
            // fade-from-black must still finish (it used to freeze, leaving a black screen).
            Time.timeScale = 0f;
            float end = Time.realtimeSinceStartup + 2f;
            while (Time.realtimeSinceStartup < end)
                yield return null;

            var fades = FindFades().ToList();
            Assert.IsNotEmpty(fades, $"{scene} should start with a fade-in");
            foreach (var fade in fades)
            {
                var image = fade.GetComponent<UnityEngine.UI.Image>();
                bool cleared = !fade.gameObject.activeInHierarchy || image.color.a < 0.05f;
                Assert.IsTrue(cleared, $"{fade.name} still covers the screen (alpha {image.color.a:F2}) while the game is paused");
            }
        }

        // GDTFadeEffect lives in Assembly-CSharp, which test assemblies cannot reference.
        static IEnumerable<MonoBehaviour> FindFades() =>
            Object.FindObjectsOfType<MonoBehaviour>(true).Where(b => b.GetType().Name == "GDTFadeEffect");

        static readonly string[] Levels = { GameScenes.Level1, GameScenes.Level2 };

        [UnityTest]
        public IEnumerator Level_IntroScreenIsVisibleWhileTheGameIsPaused([ValueSource(nameof(Levels))] string scene)
        {
            string introScreen = GameScenes.StartsWithNewSpellScreen(scene) ? "GainedNewSpellScreen" : "DisclaimerScreen";
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);

            // The intro pauses the game shortly after the level starts.
            float end = Time.realtimeSinceStartup + 10f;
            while (Time.timeScale > 0f && Time.realtimeSinceStartup < end)
                yield return null;
            Assert.AreEqual(0f, Time.timeScale, $"{scene} should pause on its intro screen");

            // The player can only leave the pause through that screen, so it must be visible
            // (it used to be hidden together with its parent HUD canvas, freezing the game).
            var screen = SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .FirstOrDefault(t => t.name == introScreen);
            Assert.IsNotNull(screen, $"{introScreen} not found in {scene}");
            Assert.IsTrue(screen.gameObject.activeInHierarchy, $"{introScreen} is not visible while the game is paused");
        }

        [UnityTest]
        public IEnumerator LightSpell_CanTargetEveryPlatformOfTheLevel([ValueSource(nameof(Levels))] string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            yield return null; // let Start run

            // PlayerSkills.LightSkill calls Activate on every HiddenPlatform in range,
            // including the disabled ones on regular platforms (it used to throw there).
            var platforms = Object.FindObjectsOfType<MonoBehaviour>(true)
                .Where(b => b.GetType().Name == "HiddenPlatform").ToList();
            Assert.IsNotEmpty(platforms, $"{scene} should have platforms that react to the light spell");
            foreach (var platform in platforms)
                platform.GetType().GetMethod("Activate").Invoke(platform, null);
        }
    }
}
