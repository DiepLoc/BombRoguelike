using System.Collections;
using UnityEngine;

public class DmgFlash : MonoBehaviour
{
    private SpriteRenderer spriteRender;

    [SerializeField] private Material flashMaterial;


    [SerializeField] private float flashTime = 1;
    private Material baseM;

    private Coroutine coroutine;


    private void Awake()
    {
        spriteRender = GetComponent<SpriteRenderer>();
        baseM = spriteRender.material;
    }

    public void OnFlash()
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        coroutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        spriteRender.material = flashMaterial;
        yield return new WaitForSeconds(flashTime);

        spriteRender.material = baseM;
    }
}
