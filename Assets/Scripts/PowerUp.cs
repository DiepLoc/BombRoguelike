using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private PowerUpConfig config;

    [SerializeField] private int kbForce = 10;

    private SpriteRenderer spriteRender;
    private Rigidbody2D rb;

    public PowerUpConfig Config => config;
    private void Awake()
    {
        spriteRender = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Init(PowerUpConfig c)
    {
        config = c;
        if (config.Sprite != null)
        {
            spriteRender.sprite = config.Sprite;
        }
        spriteRender.color = config.Color;
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(
            direction.normalized * kbForce,
            ForceMode2D.Impulse
        );
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hurtbox") && collision.transform.root.CompareTag("Player"))
        {
            var stats = collision.GetComponentInParent<Stats>();
            config.OnApply(stats);
            EventManager.RaisePickPowerUp(collision.GetComponent<Player>(), this);
            PoolManager.Instance.Release(PoolManager.PoolTypes.PowerUp, gameObject);
        }
    }
}
