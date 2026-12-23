using UnityEngine;

[CreateAssetMenu(fileName = "NewPowerUpConfig", menuName = "Game/Power Up/Power Up Config")]
public class PowerUpConfig : ScriptableObject
{
    public int Speed;
    public int DashSpeed;
    public int BombNum;
    public int BombRadius;
    public string PickUpText;
    public Color PickUpTextColor;
    public Sprite Sprite;

    public Color Color;

    public void OnApply(Stats stats)
    {
        stats.OnSpeedUp(Speed);
        stats.OnDashUp(DashSpeed);
        stats.OnBombNumUp(BombNum);
        stats.OnBombRadiusUp(BombRadius);
    }
}
