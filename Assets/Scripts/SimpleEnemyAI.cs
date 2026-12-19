using UnityEngine;

public class SimpleEnemyAI : BaseEnemyAI
{
    protected override void UpdateAI(Player p)
    {
        SimepleMoveToPlayer(p);
    }
}
