using System.Collections;
using UnityEngine;

public class VRScreenFader : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float defaultDuration = 1.0f;
    public bool fadeInOnStart = true;

    private void Start()
    {
        if (fadeInOnStart)
        {
            canvasGroup.alpha = 1f;
            FadeIn(defaultDuration);
        }
        else
        {
            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(false);
        }
    }

    public void FadeOut(float duration = -1f)
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(1f, duration < 0 ? defaultDuration : duration));
    }

    public void FadeIn(float duration = -1f)
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(0f, duration < 0 ? defaultDuration : duration));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration)
    {
        canvasGroup.gameObject.SetActive(true);
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        // Disable when transparent to save VR rendering overhead
        if (Mathf.Approximately(targetAlpha, 0f))
        {
            canvasGroup.gameObject.SetActive(false);
        }
    }
}

