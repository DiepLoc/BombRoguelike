using System.Collections.Generic;
using UnityEngine;
using static PoolManager;
[CreateAssetMenu(fileName = "NewWave", menuName = "Game/Wave/Wave Config")]
public class WaveConfig : ScriptableObject
{
    public SpawnMinionEntry[] minionEntries;
    public int maxMinions;

    public SpawnBossEntry[] bossEntries;
    public int maxBosses;

}

[System.Serializable]
public class SpawnBossEntry
{
    public PoolTypes poolType;
    public BossConfig[] bossConfigs;
    public int quantity;
    public float spawnInterval;
}

[System.Serializable]
public class SpawnMinionEntry
{
    public PoolTypes poolType;
    public int quantity;
    public float spawnInterval;
}