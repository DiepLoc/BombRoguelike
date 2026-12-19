using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Collider2D collid;
    private Stats stats;

    private int bombNum => 1 + stats.BombNum;
    private int currentBombCount = 0;


    [SerializeField] private Movement movement;


    private void Awake()
    {
        collid = GetComponent<Collider2D>();
        stats = GetComponent<Stats>();
    }

    private void OnEnable()
    {
        EventManager.OnBombExploded += HandleBombExploded;
    }

    private void OnDisable()
    {
        EventManager.OnBombExploded -= HandleBombExploded;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        var moveInput = context.ReadValue<Vector2>().normalized;
        movement.OnMove(moveInput);
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (currentBombCount >= bombNum) return;

            Vector2 center = collid.bounds.center;
            var newPos = center + movement.LastDirection * 0.1f;

            var bomb = PoolManager.Instance.Get(PoolManager.PoolTypes.Bomb, newPos);
            bomb.GetComponent<Bomb>().Init(gameObject);

            currentBombCount += 1;

            EventManager.RaisePlayerAttack();
        }
    }

    private void HandleBombExploded(Bomb bomb)
    {
        if (bomb.OwnerStats == stats)
        {
            currentBombCount -= 1;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            movement.OnDash();
        }
    }
}
