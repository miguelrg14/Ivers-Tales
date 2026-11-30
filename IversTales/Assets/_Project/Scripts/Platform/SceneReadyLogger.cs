using UnityEngine;
using UnityEngine.SceneManagement;

namespace IversTales.Platform
{
    /// <summary>
    /// Logs "[IversTales] Scene ready: &lt;scene&gt;" on the first frame after a scene
    /// has loaded, once every object in it has run Awake and Start. The browser
    /// smoke test in e2e/ waits for this message before taking screenshots.
    /// </summary>
    public static class SceneReadyLogger
    {
        public const string Prefix = "[IversTales] Scene ready: ";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var reporter = new GameObject(nameof(SceneReadyLogger)) { hideFlags = HideFlags.HideAndDontSave };
            Object.DontDestroyOnLoad(reporter);
            reporter.AddComponent<Reporter>().sceneName = scene.name;
        }

        sealed class Reporter : MonoBehaviour
        {
            internal string sceneName;

            void Start()
            {
                Debug.Log(Prefix + sceneName);
                Destroy(gameObject);
            }
        }
    }
}
