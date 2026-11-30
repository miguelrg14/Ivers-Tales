using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace IversTales.Platform
{
    /// <summary>
    /// The levels register their NavMesh from a NavMeshSurface component. In some
    /// players (seen in the WebGL build) enemy NavMeshAgents are created before that
    /// surface is enabled and log "Failed to create agent because there is no valid
    /// NavMesh", leaving them unable to move. Once the scene has loaded (all Awake and
    /// OnEnable calls done, before any Start) every enabled agent that is still off the
    /// NavMesh is re-enabled so it gets placed on the now-registered NavMesh.
    /// </summary>
    public static class NavMeshAgentRecovery
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            int recovered = 0, stillOff = 0;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (NavMeshAgent agent in root.GetComponentsInChildren<NavMeshAgent>())
                {
                    if (!agent.enabled || agent.isOnNavMesh) continue;
                    agent.enabled = false;
                    agent.enabled = true;
                    if (agent.isOnNavMesh) recovered++;
                    else stillOff++;
                }
            }
            if (recovered + stillOff > 0)
                Debug.Log($"[IversTales] NavMesh agents re-placed in {scene.name}: {recovered} recovered, {stillOff} still off the NavMesh.");
        }
    }
}
