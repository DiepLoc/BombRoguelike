using Unity.VisualScripting;
using UnityEngine;
using static PoolManager;

public class Particle : MonoBehaviour
{
    private PoolTypes particlePool;
    private Transform parent;

    private bool hasParent;

    public void Init(PoolTypes type, Transform p = null)
    {
        particlePool = type;
        parent = p;
        hasParent = parent != null;
    }

    private void OnParticleSystemStopped()
    {
        PoolManager.Instance.Release(particlePool, gameObject);
    }

    private void Update()
    {
        if (hasParent && parent == null)
        {
            hasParent = false;
            parent = null;
        }
    }



    private void FixedUpdate()
    {
        if (hasParent && parent != null)
        {
            transform.position = parent.position;
        }
    }
}
