using UnityEngine;

public class BossAI : BaseEnemyAI
{
    [SerializeField] private BossConfig BossConfig;

    private Vector2[] AvailableDashDirections => BossConfig.DashableDirection;
    private Health health;

    protected override void Awake()
    {
        health = GetComponent<Health>();
        base.Awake();
    }

    public void Init(BossConfig vBossConfig)
    {
        BossConfig = vBossConfig;
        OnApplyConfig();
    }

    private void Start()
    {
        if (BossConfig != null)
        {
            OnApplyConfig();
        }
    }

    private void OnApplyConfig()
    {
        health.Init(BossConfig.MaxHP);
        movement.Init(BossConfig.BaseSpeed, BossConfig.DashStrength, BossConfig.DashTime, BossConfig.DashCd);
        Debug.Log($" sp {spriteRenderer == null}");
        Debug.Log($" bc {BossConfig == null}");
        spriteRenderer.sprite = BossConfig.Sprite;
    }

    protected override void UpdateAI(Player p)
    {
        var isDash = DashToPlayer(p);
        if (!isDash)
        {
            SimepleMoveToPlayer(p);
        }
    }

    private bool DashToPlayer(Player p)
    {
        if (p == null
            || !movement.Dashable
            || AvailableDashDirections.Length == 0)
            return false;
        Debug.Log("dashing");

        var direction = BestDashDirection(p.transform.position, transform.position);
        movement.OnDash(direction);

        return true;
    }

    private Vector2 BestDashDirection(Vector2 playerPos, Vector2 currentPos)
    {
        var direction = playerPos - currentPos;

        Vector2 bestDirection = AvailableDashDirections[0];
        float minAngle = Mathf.Infinity;

        foreach (Vector2 availableDirection in AvailableDashDirections)
        {
            float angle = Vector2.Angle(direction, availableDirection);

            if (angle < minAngle)
            {
                minAngle = angle;
                bestDirection = availableDirection;
            }
        }

        return bestDirection;
    }
}
