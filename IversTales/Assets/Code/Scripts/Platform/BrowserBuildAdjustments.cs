using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace IversTales.Platform
{
    /// <summary>
    /// WebGL build (GitHub Pages): Application.Quit does nothing in a browser tab,
    /// so every button whose OnClick calls a Quit method is hidden.
    /// </summary>
    public static class BrowserBuildAdjustments
    {
        public const string QuitMethodName = "Quit";

#if UNITY_WEBGL && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Button button in root.GetComponentsInChildren<Button>(true))
                    if (CallsQuit(button)) button.gameObject.SetActive(false);
        }
#endif

        public static bool CallsQuit(Button button)
        {
            if (button == null) return false;
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
                if (button.onClick.GetPersistentMethodName(i) == QuitMethodName) return true;
            return false;
        }
    }
}
