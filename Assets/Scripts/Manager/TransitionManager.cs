using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance { get; private set; }


    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float transitionDuration = 0.5f;
    [SerializeField] private float transitionWait = 0.5f;
    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadSceneWithTransition(string name)
    {
        //SceneManager.LoadSceneAsync(name);
        StartCoroutine(TransitionToScene(name));
    }


    private IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / transitionDuration
            );

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                t
            );

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    public IEnumerator TransitionToScene(string sceneName)
    {
        if (isTransitioning)
            yield break;

        isTransitioning = true;

        canvasGroup.blocksRaycasts = true;

        // Fade out
        yield return Fade(0, 1f);

        // Load Scene
        yield return SceneManager.LoadSceneAsync(sceneName);

        yield return new WaitForSeconds(transitionWait);

        // Fade in
        yield return Fade(1, 0);

        canvasGroup.blocksRaycasts = false;

        isTransitioning = false;
    }
}
