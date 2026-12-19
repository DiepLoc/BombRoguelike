using UnityEngine;
using static PoolManager;

[CreateAssetMenu(fileName = "NewPoolConfig", menuName = "Game/Pooling/Pool Config")]
public class PoolConfig : ScriptableObject
{
    public PoolTypes poolType;
    public GameObject prefab;

    public int defaultCapacity = 10;
    public int maxSize = 50;
}
