using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private AnimationCurve growCurve;
    [SerializeField] private AnimationCurve shrinkCurve;
    [Header("Duration")]
    [SerializeField] private float growDuration = 0.2f;
    [SerializeField] private float shrinkDuration = 0.3f;

    [SerializeField] private int kbForce;


    [SerializeField] private int dmg = 2;

    private float startTime;

    private void OnEnable()
    {
        StartCoroutine(ExplosionAnimation());
    }

    private IEnumerator ExplosionAnimation()
    {
        startTime = Time.time;
        transform.localScale = Vector3.zero;

        // Grow
        yield return Utils.ScaleOverTime(
            Vector3.zero,
            Vector3.one,
            growDuration,
            growCurve,
            transform
        );

        // Shrink
        yield return Utils.ScaleOverTime(
            Vector3.one,
            Vector3.zero,
            shrinkDuration,
            shrinkCurve,
            transform
        );

        PoolManager.Instance.Release(PoolManager.PoolTypes.Explosion, gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bomb"))
        {
            var bomb = collision.GetComponent<Bomb>();
            if (bomb.StartTime <= startTime)
            {
                bomb.OnChainExplode();
            }
        }
        //else if (collision.CompareTag("PowerUp"))
        //{
        //    PoolManager.Instance.Release("PowerUp", collision.gameObject);
        //}
        else if (collision.gameObject.CompareTag("Hurtbox") && !collision.transform.root.CompareTag("Player"))
        {
            var health = collision.GetComponentInParent<Health>();
            if (health != null)
                health.OnTakeDamage(dmg, transform.position, kbForce);
        }

    }
}
