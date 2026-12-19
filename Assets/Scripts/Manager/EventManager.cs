using System;
using UnityEngine;

public static class EventManager
{
    public static event Action<Health> OnCharDie;
    public static void RaiseCharDie(Health health)
    {
        OnCharDie?.Invoke(health);
    }

    public static event Action<Health> OnCharTakeDmg;
    public static void RaiseCharTakeDmg(Health health)
    {
        OnCharTakeDmg?.Invoke(health);
    }


    public static event Action<Bomb> OnBombExploded;
    public static void RaiseBombExploded(Bomb bomb)
    {
        OnBombExploded?.Invoke(bomb);
    }

    public static event Action<Player, PowerUp> OnPickPowerUp;
    public static void RaisePickPowerUp(Player player, PowerUp powerUp)
    {
        OnPickPowerUp?.Invoke(player, powerUp);
    }

    public static event Action OnGameplayStart;
    public static void RaiseGameplayStart()
    {
        OnGameplayStart?.Invoke();
    }

    public static event Action OnNewPlayerJoined;
    public static void RaiseNewPlayerJoined()
    {
        OnNewPlayerJoined?.Invoke();
    }

    public static event Action OnPlayerAttack;
    public static void RaisePlayerAttack()
    {
        OnPlayerAttack?.Invoke();
    }

    public static event Action<Movement> OnDash;
    public static void RaiseDash(Movement movement)
    {
        OnDash?.Invoke(movement);
    }
}
