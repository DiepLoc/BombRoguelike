using Assets.Scripts;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public enum PoolTypes
    {
        None,
        Bomb,
        Explosion,
        Minion,
        Boss,
        PowerUp,
        AudioSource,
    }

    [SerializeField]
    private List<PoolConfig> poolConfigs;

    Dictionary<PoolTypes, GenericPool2> pools;

    public static PoolManager Instance;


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

        Debug.Log("awake pooling");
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
        Debug.Log("destroy pooling");
    }
}
