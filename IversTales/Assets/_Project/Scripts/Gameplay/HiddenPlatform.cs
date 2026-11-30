using UnityEngine;

/// <summary>
/// Platform that is invisible until the player casts the light spell. The spell
/// plays a dissolve effect ("_Dissolve" shader property) that makes the platform
/// appear; casting it again makes it disappear. The collider is always active,
/// so the platform can be walked on even when it cannot be seen.
/// </summary>
public class HiddenPlatform : MonoBehaviour
{
    public AnimationCurve fadeIn;
    public float spawnEffectTime = 2;
    public float pause = 1;
    [Tooltip("Speed of the dissolve effect (full cycle per second).")]
    [SerializeField] float dissolveSpeed = 1f;

    static readonly int DissolveProperty = Shader.PropertyToID("_Dissolve");

    Renderer rend;
    Material[] materials;
    bool initiallyVisible;
    bool isPlayerOnPlatform;
    bool effectRunning;
    bool appearing = true;
    float dissolve;

    void Start()
    {
        if (!EnsureRenderer()) return;
        initiallyVisible = rend.enabled;
        rend.enabled = false;
    }

    /// <summary>Finds the renderer and instances its materials once. False if the platform has no renderer.</summary>
    bool EnsureRenderer()
    {
        if (rend != null) return true;
        rend = GetComponentInChildren<Renderer>(true);
        if (rend == null)
        {
            Debug.LogWarning($"{nameof(HiddenPlatform)} on '{name}' has no Renderer in its children; the light spell will ignore it.", this);
            enabled = false;
            return false;
        }
        materials = rend.materials; // instanced once, reused by the effect
        return true;
    }

    void Update()
    {
        if (!effectRunning) return;

        if (appearing)
        {
            dissolve -= Time.deltaTime * dissolveSpeed;
            if (dissolve <= 0f) { dissolve = 0f; appearing = false; effectRunning = false; }
        }
        else
        {
            dissolve += Time.deltaTime * dissolveSpeed;
            if (dissolve >= 1f) { dissolve = 1f; appearing = true; effectRunning = false; rend.enabled = false; }
        }

        foreach (var material in materials)
            material.SetFloat(DissolveProperty, dissolve);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) isPlayerOnPlatform = true;
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) isPlayerOnPlatform = false;
    }

    /// <summary>Called by the light spell. Ignored while the player is standing on the platform.</summary>
    public void Activate()
    {
        // A disabled component never ran Start (and would not animate), so it ignores the spell.
        if (!isActiveAndEnabled || isPlayerOnPlatform || !EnsureRenderer()) return;
        effectRunning = true;
        rend.enabled = true;
        dissolve = appearing ? 1f : 0f;
    }

    public void RestoreInitialState()
    {
        if (!isPlayerOnPlatform && rend != null) rend.enabled = initiallyVisible;
    }
}
