using System;
using UnityEngine;

public class FloatingTextManager : MonoBehaviour
{

    private Action<Player, PowerUp> pickPowerUpHandler;
    private void Awake()
    {
        pickPowerUpHandler = (p, power) =>
        {
            var floatingObj = PoolManager.Instance.Get(PoolManager.PoolTypes.SimpleFloatingText, power.transform.position);
            var floating = floatingObj.GetComponent<FloatingText>();
            floating.OnDone += () => PoolManager.Instance.Release(PoolManager.PoolTypes.SimpleFloatingText, floatingObj);
            floating.Show(power.Config.PickUpText, power.Config.PickUpTextColor);
        };
    }



    private void OnEnable()
    {
        EventManager.OnPickPowerUp += pickPowerUpHandler;
    }

    private void OnDisable()
    {
        EventManager.OnPickPowerUp -= pickPowerUpHandler;
    }


}
