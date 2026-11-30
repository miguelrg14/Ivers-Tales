using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace IversTales.Tests
{
    /// <summary>
    /// Smoke test: loads every scene of the build and lets it run for a few
    /// seconds. The Unity Test Framework fails the test on any error or exception
    /// logged meanwhile (Debug.Log messages and warnings are allowed).
    /// </summary>
    public class SceneSmokeTests
    {
        // Scenes enabled in File > Build Settings, in build order.
        internal static readonly string[] GameScenes = { "MainMenu New UI", "TestingLevel", "Level3Testing", "Credits" };

        [UnityTest]
        public IEnumerator Scene_LoadsAndRunsWithoutErrors([ValueSource(nameof(GameScenes))] string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);

            float end = Time.realtimeSinceStartup + 3f;
            while (Time.realtimeSinceStartup < end)
                yield return null;

            Assert.AreEqual(scene, SceneManager.GetActiveScene().name, "The scene was unloaded while running.");
        }

        [UnityTest]
        public IEnumerator SceneReady_IsLoggedWhenTheSceneStarts()
        {
            // The browser smoke test (e2e/) waits for this exact message.
            LogAssert.Expect(LogType.Log, "[IversTales] Scene ready: " + GameScenes[0]);
            yield return SceneManager.LoadSceneAsync(GameScenes[0], LoadSceneMode.Single);
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator MainMenu_PlayButtonLoadsTheFirstLevel()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes[0], LoadSceneMode.Single);
            yield return null;

            // Same call the Play button makes; the browser test uses it too.
            var manager = GameObject.Find("UI_MainMenu_Manager");
            Assert.IsNotNull(manager, "UI_MainMenu_Manager not found in the main menu");
            manager.SendMessage("Play");

            float end = Time.realtimeSinceStartup + 30f;
            while (SceneManager.GetActiveScene().name != GameScenes[1] && Time.realtimeSinceStartup < end)
                yield return null;
            Assert.AreEqual(GameScenes[1], SceneManager.GetActiveScene().name);
        }

        [UnityTest]
        public IEnumerator MainMenu_QuitButtonIsWiredSoTheBrowserBuildCanHideIt()
        {
            yield return SceneManager.LoadSceneAsync(GameScenes[0], LoadSceneMode.Single);

            int quitButtons = Object.FindObjectsOfType<UnityEngine.UI.Button>(true)
                .Count(button => Enumerable.Range(0, button.onClick.GetPersistentEventCount())
                    .Any(i => button.onClick.GetPersistentMethodName(i) == "Quit"));
            Assert.Greater(quitButtons, 0, "BrowserBuildAdjustments hides buttons whose OnClick calls Quit.");
        }
    }
}
