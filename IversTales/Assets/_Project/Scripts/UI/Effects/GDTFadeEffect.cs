using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fades a full-screen <see cref="Image"/> between two colours (used for the
/// fade-from-black when a scene starts).
/// The fade runs on unscaled time: the level's intro screens pause the game
/// (Time.timeScale = 0) shortly after loading, and a fade driven by scaled time
/// would freeze there and leave the screen black.
/// </summary>
[RequireComponent(typeof(Image))]
public class GDTFadeEffect : MonoBehaviour
{
    public bool playOnAwake = true;
    public Color firstColor;
    public Color lastColor;
    [Tooltip("Duration of one fade, in seconds (unscaled time).")]
    public float timeEffect;
    public float initialDelay;
    public bool firstToLast = true;
    public bool pingPong;
    public float pingPongDelay;
    public bool disableWhenFinish = true;
    public float disableDelay;

    Image image;
    float currentValue;
    bool performEffect;
    bool finished;
    bool halfCycle;
    bool goingToLast;
    bool waitingHalfCycle;

    void OnEnable()
    {
        halfCycle = false;
        waitingHalfCycle = false;
        finished = false;
        goingToLast = firstToLast;
        if (image == null) image = GetComponent<Image>();

        currentValue = firstToLast ? 0f : 1f;
        image.color = firstToLast ? firstColor : lastColor;

        if (playOnAwake && !performEffect)
            StartCoroutine(AfterRealtime(initialDelay, StartEffect));
    }

    void Update()
    {
        if (!performEffect || waitingHalfCycle) return;

        bool reachedEnd = Step(Time.unscaledDeltaTime);
        image.color = Color.Lerp(firstColor, lastColor, currentValue);
        if (!reachedEnd) return;

        if (pingPong && !halfCycle)
        {
            // First half done: wait, then fade back the other way.
            waitingHalfCycle = true;
            StartCoroutine(AfterRealtime(pingPongDelay, HalfCycleDelay));
            return;
        }

        performEffect = false;
        finished = true;
        if (disableWhenFinish)
            StartCoroutine(AfterRealtime(disableDelay, Disable));
    }

    /// <summary>Advances the fade; returns true when it reaches its target.</summary>
    bool Step(float deltaTime)
    {
        // timeEffect <= 0 means an instant fade.
        float delta = timeEffect > 0f ? deltaTime / timeEffect : 1f;
        if (goingToLast)
        {
            currentValue = Mathf.Min(1f, currentValue + delta);
            return currentValue >= 1f;
        }
        currentValue = Mathf.Max(0f, currentValue - delta);
        return currentValue <= 0f;
    }

    static IEnumerator AfterRealtime(float seconds, System.Action action)
    {
        if (seconds > 0f) yield return new WaitForSecondsRealtime(seconds);
        else yield return null;
        action();
    }

    void Disable() => gameObject.SetActive(false);

    void HalfCycleDelay()
    {
        halfCycle = true;
        waitingHalfCycle = false;
        goingToLast = !goingToLast;
    }

    /// <summary>True once the whole effect (including the ping-pong half) has finished.</summary>
    public bool HasFinished() => finished;

    public bool IsPingPongInHalfCycle() => halfCycle;

    public void StartEffect()
    {
        performEffect = true;
        finished = false;
    }
}
