
using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;
using static WaveManager;

public class WaveManager : MonoBehaviour
{
    public enum WaveStates
    {
        Spawning,
        InProgress,
        Completed,
    }

    [SerializeField] private Vector2 spawnRangeX;
    [SerializeField] private Vector2 spawnRangeY;
    [SerializeField] private float startWaveDelay;

    [SerializeField] private WaveConfig[] waveConfigs;

    [SerializeField] private int currentWaveIndex = 0;
    private int aliveMinionCount = 0;
    private int aliveBossCount = 0;
    [SerializeField] private WaveStates waveState;

    public WaveStates WaveState => waveState;

    private int activeSpawnCoroutines = 0;

    public void StartWave1()
    {
        StartCoroutine(StartWave(currentWaveIndex));
    }

    public bool NextWave()
    {
        if (waveState != WaveStates.Completed) return false;

        if (currentWaveIndex >= waveConfigs.Length - 1)
        {
            return false;
        }

        currentWaveIndex++;
        StartCoroutine(StartWave(currentWaveIndex));
        return true;
    }

    IEnumerator StartWave(int index)
    {
        var wave = waveConfigs[index];

        waveState = WaveStates.Spawning;

        yield return new WaitForSeconds(startWaveDelay);

        foreach (var item in wave.minionEntries)
        {
            StartCoroutine(StartMinionEntry(item, wave.maxMinions));
        }
        foreach (var item in wave.bossEntries)
        {
            StartCoroutine(StartBossEntry(item, wave.maxBosses));
        }

        yield return new WaitUntil(
            () => activeSpawnCoroutines == 0
        );

        waveState = WaveStates.InProgress;

        while (aliveMinionCount > 0 || aliveBossCount > 0)
        {
            yield return null;
        }

        waveState = WaveStates.Completed;

        yield return new WaitForSeconds(3);

        NextWave();
    }

    IEnumerator StartMinionEntry(SpawnMinionEntry entry, int maxCount)
    {
        activeSpawnCoroutines++;

        for (int i = 0; i < entry.quantity; i++)
        {
            if (aliveMinionCount >= maxCount)
            {
                i--;
            }
            else
            {
                Action<Warning> spawnCb = w =>
                {
                    var obj = PoolManager.Instance.Get(entry.poolType, w.transform.position);
                };

                SpawnEnemy(spawnCb, GetRandomPos());

                aliveMinionCount++;
            }

            yield return new WaitForSeconds(entry.spawnInterval);
        }

        activeSpawnCoroutines--;
    }


    IEnumerator StartBossEntry(SpawnBossEntry entry, int maxCount)
    {
        activeSpawnCoroutines++;

        for (int i = 0; i < entry.quantity; i++)
        {
            if (aliveBossCount >= maxCount)
            {
                i--;
            }
            else
            {
                Action<Warning> spawnCb = w =>
                {
                    var obj = PoolManager.Instance.Get(entry.poolType, w.transform.position);

                    var randomBossConfig = entry.bossConfigs[UnityEngine.Random.Range(0, entry.bossConfigs.Length)];
                    obj.GetComponent<BossAI>().Init(randomBossConfig);
                };

                SpawnEnemy(spawnCb, GetRandomPos());

                aliveBossCount++;
            }

            yield return new WaitForSeconds(entry.spawnInterval);
        }
        activeSpawnCoroutines--;
    }

    private void SpawnEnemy(Action<Warning> spawnCb, Vector2 position)
    {
        var warningObj = PoolManager.Instance.Get(PoolManager.PoolTypes.Warning, position);

        var warning = warningObj.GetComponent<Warning>();

        warning.OnDone += w =>
        {
            spawnCb?.Invoke(w);
            PoolManager.Instance.Release(PoolManager.PoolTypes.Warning, w.gameObject);
        };

        warning.Play(2);
    }


    private void OnEnable()
    {
        EventManager.OnGameplayStart += StartWave1;
        EventManager.OnCharDied += HandleEnemyDied;
    }

    private void OnDisable()
    {
        EventManager.OnGameplayStart -= StartWave1;
        EventManager.OnCharDied -= HandleEnemyDied;
    }

    private void HandleEnemyDied(Health health)
    {
        if (health.CompareTag("Enemy"))
        {
            if (health.GetComponent<BossAI>() != null)
            {
                aliveBossCount--;
            }
            else if (health.GetComponent<SimpleEnemyAI>() != null)
            {
                aliveMinionCount--;
            }
            else
            {
                Debug.LogError("unexpected code reached");
            }
        }
    }

    private Vector2 GetRandomPos()
    {
        var x = UnityEngine.Random.Range(spawnRangeX.x, spawnRangeX.y);
        var y = UnityEngine.Random.Range(spawnRangeY.x, spawnRangeY.y);
        return new Vector2(x, y);
    }
}
