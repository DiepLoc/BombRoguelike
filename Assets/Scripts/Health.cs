using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public enum LifeStates
    {
        Alive,
        Dying,
        Dead,
    }
    public bool IsAlive => LifeState == LifeStates.Alive;

    private DmgFlash flashComp;

    [SerializeField] private Slider healthBar;

    [SerializeField] private TMP_Text healthText;
    [SerializeField] private GameObject healthUI;

    [SerializeField] private PoolManager.PoolTypes poolType;



    public int health;
    public int maxHealth;

    public float takeDmgCd;

    private bool canTakeDmg = true;

    private Knockback kb;
    private LifeStates lifeState;
    public LifeStates LifeState => lifeState;
    private Collider2D[] colliders;

    private Animator animator;

    private void Awake()
    {
        flashComp = GetComponent<DmgFlash>();
        kb = GetComponent<Knockback>();
        colliders = GetComponentsInChildren<Collider2D>(includeInactive: true);
        animator = GetComponent<Animator>();
    }

    public void Init(int maxHp)
    {
        health = maxHp;
        maxHealth = maxHp;
    }

    private void OnEnable()
    {
        health = maxHealth;
        lifeState = LifeStates.Alive;
        foreach (var collider in colliders)
        {
            collider.enabled = true;
        }
        healthUI.SetActive(true);

        UpdateHealthBar();
    }


    public void OnTakeDamage(int dmg, Vector2 dmgPos, float kbForce)
    {
        if (!canTakeDmg || lifeState != LifeStates.Alive) return;

        health -= dmg;
        health = Mathf.Max(health, 0);

        var direction = (Vector2)(transform.position) - dmgPos;
        direction = direction.normalized;

        kb.ApplyKnockback(direction, kbForce);

        EventManager.RaiseCharTakeDmg(this);

        if (health <= 0)
        {
            StartCoroutine(DyingRoutine());
        }
        else
        {
            StartCoroutine(StartTakeDmgCd());
        }

        UpdateHealthBar();
    }

    IEnumerator DyingRoutine()
    {
        lifeState = LifeStates.Dying;
        foreach (var collider in colliders)
        {
            collider.enabled = false;
        }

        EventManager.RaiseStartDying(this);
        healthUI.SetActive(false);

        yield return new WaitForSeconds(2f);

        OnDead();
    }

    private void OnDead()
    {
        if (lifeState != LifeStates.Dying) return;

        lifeState = LifeStates.Dead;

        EventManager.RaiseCharDied(this);

        animator.Rebind();

        if (poolType != PoolManager.PoolTypes.None)
        {
            PoolManager.Instance.Release(poolType, gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    IEnumerator StartTakeDmgCd()
    {
        canTakeDmg = false;
        flashComp.OnFlash();
        yield return new WaitForSeconds(takeDmgCd);
        canTakeDmg = true;
    }

    private void UpdateHealthBar()
    {
        healthBar.maxValue = maxHealth;
        healthBar.value = health;

        healthText.text = $"{health}/{maxHealth}";
    }
}
