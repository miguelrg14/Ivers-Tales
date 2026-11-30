using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IversTales.Tests
{
    /// <summary>
    /// Checks that the project is in a buildable state: the build contains the
    /// game scenes and none of them has broken script references.
    /// </summary>
    public class ProjectIntegrityTests
    {
        // Scenes enabled in File > Build Settings, in build order.
        internal static readonly string[] GameScenes = { "MainMenu New UI", "TestingLevel", "Level3Testing", "Credits" };

        [Test]
        public void BuildSettings_ContainTheGameScenesInOrder()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => Path.GetFileNameWithoutExtension(s.path)).ToArray();
            CollectionAssert.AreEqual(GameScenes, scenes);
        }

        [Test]
        public void BuildSettings_ScenesExistOnDisk()
        {
            foreach (var scene in EditorBuildSettings.scenes.Where(s => s.enabled))
                Assert.IsTrue(File.Exists(scene.path), $"Missing scene file: {scene.path}");
        }

        [TestCaseSource(nameof(GameScenes))]
        public void Scene_HasNoMissingScripts(string sceneName)
        {
            var path = EditorBuildSettings.scenes.First(s => Path.GetFileNameWithoutExtension(s.path) == sceneName).path;
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            var broken = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Where(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0)
                .Select(t => t.name)
                .ToList();

            Assert.IsEmpty(broken, $"{sceneName}: objects with missing scripts: " + string.Join(", ", broken));
        }
    }
}
