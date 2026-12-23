using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{

    [SerializeField] private PowerUpConfig[] powerUps;



    public PowerUp GetRandomPowerUpConfig(Vector2 pos)
    {
        var powerUp = PoolManager.Instance.Get(PoolManager.PoolTypes.PowerUp, pos);

        var randomConfig = powerUps[Random.Range(0, powerUps.Length)];

        var powerUpComp = powerUp.GetComponent<PowerUp>();
        powerUpComp.Init(randomConfig);

        return powerUpComp;
    }

    private void HandleObjectDie(Health health)
    {
        if (health.CompareTag("Enemy"))
        {
            var powerUp = GetRandomPowerUpConfig(health.transform.position);
            powerUp.Launch(Random.insideUnitSphere.normalized);
        }
    }

    private void OnEnable()
    {
        EventManager.OnCharDied += HandleObjectDie;
    }

    private void OnDisable()
    {
        EventManager.OnCharDied -= HandleObjectDie;
    }
}
