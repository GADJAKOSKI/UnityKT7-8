
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Fade Settings")]
    public CanvasGroup fadePanel;
    public float fadeDuration = 1.5f;

    private bool isTransitioning;

    public void LoadGameScene()
    {
        if (isTransitioning)
            return;

        StartCoroutine(Transition());
    }

    private IEnumerator Transition()
    {
        isTransitioning = true;

        yield return StartCoroutine(Fade(0f, 1f));

        yield return SceneManager.LoadSceneAsync("GameScene");
    }

    public IEnumerator Fade(float start, float end)
    {
        float elapsed = 0f;

        fadePanel.alpha = start;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);

            fadePanel.alpha = Mathf.Lerp(start, end, t);

            yield return null;
        }

        fadePanel.alpha = end;
    }
}
