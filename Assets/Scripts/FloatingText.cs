using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float duration = 1f;
    [SerializeField] private float moveDistance = 0.8f;
    [SerializeField] private AnimationCurve moveCurve;
    [SerializeField] private MeshRenderer meshRenderer;

    public event Action OnDone;
    private Coroutine floatingCoroutine;

    private void Awake()
    {
        meshRenderer.sortingLayerName = "WorldUI";

    }



    public void Show(string message, Color color)
    {
        if (floatingCoroutine != null)
            StopCoroutine(floatingCoroutine);

        text.text = message;
        text.color = color;

        floatingCoroutine = StartCoroutine(FloatingRoutine());
    }

    private IEnumerator FloatingRoutine()
    {
        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + Vector3.up * moveDistance;

        Color startColor = text.color;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            transform.position = Vector3.Lerp(
                startPosition,
                endPosition,
                moveCurve.Evaluate(t)
            //t
            );

            // Fade out
            Color color = startColor;
            color.a = Mathf.Lerp(startColor.a, 0f, t);

            text.color = color;

            yield return null;
        }

        OnDone?.Invoke();

        floatingCoroutine = null;
        OnDone = null;

        gameObject.SetActive(false);
    }
}
