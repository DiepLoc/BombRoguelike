using System;
using UnityEngine;
using static PoolManager;

public class ParticleManager : MonoBehaviour
{

    private Action<Health> diedHandler;
    private Action<Health> hitHandler;
    private void Awake()
    {
        diedHandler = (h) => OnPlayParticle(PoolTypes.ParticleObjDied, h.transform);
        hitHandler = (h) => OnPlayParticle(PoolTypes.ParticleHit, h.transform);
    }

    private void OnPlayParticle(PoolTypes particlePool, Transform parent = null)
    {
        var particleObj = PoolManager.Instance.Get(particlePool, parent?.position ?? Vector2.zero);

        var particle = particleObj.GetComponent<Particle>();
        particle.Init(particlePool, parent);
    }

    private void OnEnable()
    {
        EventManager.OnCharDied += diedHandler;
        EventManager.OnCharTakeDmg += hitHandler;
    }

    private void OnDisable()
    {
        EventManager.OnCharDied -= diedHandler;
        EventManager.OnCharTakeDmg -= hitHandler;
    }
}
