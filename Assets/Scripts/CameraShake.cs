using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [System.Serializable]
    public struct ShakeInfo
    {
        [Min(0f)]
        public float duration;
        [Min(0f)]
        public float magnitude;
    }


    [SerializeField] private ShakeInfo playerShakeInfo;


    private Vector3 originalPosition;

    private void Awake()
    {
        originalPosition = transform.localPosition;
    }


    private void OnDisable()
    {
        EventManager.OnCharTakeDmg -= HandlePlayerTakeDmgShake;
    }

    private void OnEnable()
    {
        EventManager.OnCharTakeDmg += HandlePlayerTakeDmgShake;
    }

    private void HandlePlayerTakeDmgShake(Health health)
    {
        if (health.CompareTag("Player"))
        {
            Shake(playerShakeInfo.duration, playerShakeInfo.magnitude);
        }
    }


    public void Shake(float duration, float magnitude)
    {
        StopAllCoroutines();

        originalPosition = transform.localPosition;

        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }


    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float pixelSize = 1f / Utils.PixelsPerUnit;

            float x = Mathf.Round(
                Random.Range(-magnitude, magnitude) / pixelSize
            ) * pixelSize;

            float y = Mathf.Round(
                Random.Range(-magnitude, magnitude) / pixelSize
            ) * pixelSize;

            transform.localPosition =
                originalPosition + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
    }
}
