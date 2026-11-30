using IversTales.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace IversTales.Platform
{
    /// <summary>
    /// Adjustments for the WebGL build played on GitHub Pages:
    /// <list type="bullet">
    /// <item>Application.Quit does nothing in a browser tab, so every button wired to a Quit method is hidden.</item>
    /// <item>Opening the page with <c>?graphics=low</c> halves the render scale and turns shadows off,
    /// for slow machines and for the browser smoke test (software rendering on CI).</item>
    /// </list>
    /// </summary>
    public static class BrowserBuildAdjustments
    {
        public const string QuitMethodName = "Quit";

#if UNITY_WEBGL && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            if (UrlQuery.RequestsLowGraphics(Application.absoluteURL)) ApplyLowGraphics();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => HideQuitButtons(scene);
#endif

        static void ApplyLowGraphics()
        {
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.renderScale = 0.5f;
                urp.shadowDistance = 0f;
                urp.msaaSampleCount = 1;
            }
            Debug.Log("[IversTales] Low graphics mode (graphics=low): render scale 0.5, no shadows.");
        }

        /// <summary>Deactivates the buttons of <paramref name="scene"/> whose OnClick calls a Quit method.</summary>
        public static int HideQuitButtons(Scene scene)
        {
            int hidden = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Button button in root.GetComponentsInChildren<Button>(true))
                {
                    if (!CallsQuit(button)) continue;
                    button.gameObject.SetActive(false);
                    hidden++;
                }
            }
            return hidden;
        }

        public static bool CallsQuit(Button button)
        {
            if (button == null) return false;
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            {
                if (button.onClick.GetPersistentMethodName(i) == QuitMethodName)
                    return true;
            }
            return false;
        }
    }
}
