using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public abstract class BaseEnemyAI : MonoBehaviour
{
    protected List<Player> players => GameManager.Instance.currentPlayers;

    [SerializeField] protected Movement movement;

    protected SpriteRenderer spriteRenderer;

    protected Animator animator;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }


    protected abstract void UpdateAI(Player p);

    protected void SimepleMoveToPlayer(Player p)
    {
        if (p != null)
        {
            var direction = (p.transform.position - transform.position).normalized;

            movement.OnMove(direction);
        }
        else
        {
            movement.OnMove(Vector2.zero);
        }
    }

    private Player GetNearestPlayer()
    {
        var playerList = players;
        if (playerList.Count == 0) return null;

        var minDistance = playerList.Min(e =>
        {
            var distance = Vector2.Distance(e.transform.position, transform.position);
            return distance;
        });

        var nearestPlayer = playerList.First(e => Vector2.Distance(e.transform.position, transform.position) == minDistance);
        return nearestPlayer;
    }
    // Update is called once per frame
    protected void Update()
    {
        var nearestPlayer = GetNearestPlayer();

        UpdateAI(nearestPlayer);
    }
}
