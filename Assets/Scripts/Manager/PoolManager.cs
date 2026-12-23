using Assets.Scripts;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PoolManager : MonoBehaviour
{
    public enum PoolTypes
    {
        None = 0,
        Bomb = 1,
        Explosion = 2,
        Minion = 3,
        Boss = 4,
        PowerUp = 5,
        AudioSource = 6,
        ParticleObjDied = 7,
        ParticleHit = 8,
        ParticleMove = 9,
        ParticlePowerUp = 10,
        Warning = 11,
        SimpleFloatingText = 12,
    }

    [SerializeField]
    private List<PoolConfig> poolConfigs;

    Dictionary<PoolTypes, GenericPool2> pools;

    public static PoolManager Instance { get; private set; }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);

        SetupPools();
    }

    private void SetupPools()
    {
        pools = new();
        foreach (var poolConfig in poolConfigs)
        {
            var pool = new GenericPool2(poolConfig.prefab, gameObject.transform, poolConfig.defaultCapacity, poolConfig.maxSize);
            pools.Add(poolConfig.poolType, pool);
        }
    }

    public GameObject Get(PoolTypes pool, Vector2 pos)
    {
        if (!pools.ContainsKey(pool))
        {
            Debug.LogError($"no key found: {pool}");
            return null;
        }

        var obj = pools[pool].Get();
        obj.transform.position = pos;

        return obj;
    }

    public void Release(PoolTypes pool, GameObject go)
    {
        if (!pools.ContainsKey(pool))
        {
            Debug.LogError($"no key found: {pool}");
            return;
        }

        pools[pool].Release(go);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
