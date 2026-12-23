using UnityEngine;


public class Stats : MonoBehaviour
{

    public StatsData statsData { get; private set; } = new();

    public int Speed => statsData.Speed;
    public int DashSpeed => statsData.DashSpeed;
    public int BombNum => statsData.BombNum;
    public int BombRadius => statsData.BombRadius;

    public void OnSpeedUp(int val) => statsData.Speed += val;
    public void OnDashUp(int val) => statsData.DashSpeed += val;
    public void OnBombNumUp(int val) => statsData.BombNum += val;
    public void OnBombRadiusUp(int val) => statsData.BombRadius += val;

    public void SetData(StatsData data)
    {
        statsData = data;
    }
}
