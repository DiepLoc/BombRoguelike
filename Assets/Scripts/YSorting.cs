using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class YSorting : MonoBehaviour
{
    [SerializeField] private int orderOffset = 0;
    [SerializeField] private float precision = 100f;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void LateUpdate()
    {
        float centerY = col.bounds.center.y;

        spriteRenderer.sortingOrder =
            Mathf.RoundToInt(-centerY * precision) + orderOffset;
    }
}
