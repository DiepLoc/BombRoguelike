using UnityEngine;

public class Knockback : MonoBehaviour
{
    public Vector2 KnockbackVelocity { get; private set; }
    [SerializeField] private float knockbackDecay = 12f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ApplyKnockback(Vector2 direction, float force)
    {
        direction.Normalize();

        KnockbackVelocity = direction * force;
    }

    public void UpdateKnockback(float deltaTime)
    {
        KnockbackVelocity = Vector2.MoveTowards(
            KnockbackVelocity,
            Vector2.zero,
            knockbackDecay * deltaTime
        );
    }
}
