using System;
using System.Collections;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public float ExplodeDelay;
    public float ChainExplodeDelay;
    public int Range;

    private Coroutine coroutine;

    public Stats OwnerStats { get; private set; }

    Vector2[] directions =
    {
        Vector2.up,
        Vector2.down,
        Vector2.left,
        Vector2.right
    };

    private float startTime;

    public float StartTime => startTime;


    [SerializeField] private AnimationCurve curve;


    public void Init(GameObject owner)
    {
        OwnerStats = owner.GetComponent<Stats>();
    }

    private void OnEnable()
    {
        startTime = Time.time;
        coroutine = StartCoroutine(StartExplode2(ExplodeDelay));
    }

    private void OnDisable()
    {
        OwnerStats = null;
    }


    IEnumerator StartExplode(float delay)
    {
        yield return new WaitForSeconds(delay);
        OnExplode();
    }

    IEnumerator StartExplode2(float delay)
    {
        yield return Utils.ScaleOverTime(Vector3.one, Vector3.one * 0.8f, delay / 5, curve, transform);
        yield return Utils.ScaleOverTime(Vector3.one * 0.8f, Vector3.one, delay / 5, curve, transform);
        yield return Utils.ScaleOverTime(Vector3.one, Vector3.one * 0.8f, delay / 5, curve, transform);
        yield return Utils.ScaleOverTime(Vector3.one * 0.8f, Vector3.one, delay / 5, curve, transform);
        yield return new WaitForSeconds(delay / 5);
        OnExplode();
    }

    public void OnExplode()
    {
        Vector2 bombPos = transform.position;
        PoolManager.Instance.Get(PoolManager.PoolTypes.Explosion, bombPos);

        //Instantiate(ExplodePerfab, bombPos, ExplodePerfab.transform.rotation);
        foreach (var direction in directions)
        {
            for (int i = 1; i < Range + OwnerStats.BombRadius; i++)
            {
                PoolManager.Instance.Get(PoolManager.PoolTypes.Explosion, bombPos + direction * i);
            }
        }
        EventManager.RaiseBombExploded(this);
        PoolManager.Instance.Release(PoolManager.PoolTypes.Bomb, gameObject);
    }

    public void OnChainExplode()
    {
        Debug.Log("explode bomb");
        if (coroutine != null)
            StopCoroutine(coroutine);
        coroutine = StartCoroutine(StartExplode(ChainExplodeDelay));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            OnChainExplode();
        }
    }
}
