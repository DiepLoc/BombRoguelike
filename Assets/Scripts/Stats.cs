using UnityEngine;


public class Stats : MonoBehaviour
{

    public int Speed { get; private set; }
    public int DashSpeed { get; private set; }
    public int BombNum { get; private set; }
    public int BombRadius { get; private set; }

    public void OnSpeedUp(int val) => Speed += val;
    public void OnDashUp(int val) => DashSpeed += val;
    public void OnBombNumUp(int val) => BombNum += val;
    public void OnBombRadiusUp(int val) => BombRadius += val;
}
