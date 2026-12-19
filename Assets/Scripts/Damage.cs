using UnityEngine;

public class Damage : MonoBehaviour
{

    [SerializeField] private int dmg = 1;

    [SerializeField] private int kbForce;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Hurtbox") && collision.gameObject.GetComponentInParent<Player>() != null)
        {
            var health = collision.GetComponentInParent<Health>();
            if (health != null) health.OnTakeDamage(dmg, transform.position, kbForce);
        }
    }
}
