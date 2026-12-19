using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Game/Enemy/Boss Config")]
public class BossConfig : ScriptableObject
{
    public Sprite Sprite;
    public float BaseSpeed;
    public int MaxHP;
    public Vector2[] DashableDirection;
    public float DashStrength;
    public float DashTime;
    public float DashCd;
}
