using UnityEngine;
using System.Collections;

public class ZombieStats : CharacterStats
{
    [SerializeField] private int damage;
    public float attackSpeed;
    [SerializeField] private bool canAttack;

    [Header("Score Settings")]
    [Tooltip("Small = 10, Medium = 20, Large = 30")]
    public int scoreOnDeath = 10;

    private void Start()
    {
        InitVariables();
    }

    public void DealDamage(CharacterStats statsToDamage)
    {
        statsToDamage.TakeDamage(damage);
    }

    public override void Die()
    {
        if (isDead) return;

        base.Die();

        // Add score
        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(scoreOnDeath);

        // Disable AI immediately
        ZombieController zombieController = GetComponent<ZombieController>();
        if (zombieController != null)
            zombieController.enabled = false;

        // Disable NavMeshAgent so it stops pushing the car
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // Disable the root capsule collider ONLY
        // so the car is no longer blocked by this zombie
        Collider rootCollider = GetComponent<Collider>();
        if (rootCollider != null)
            rootCollider.enabled = false;

        // Disable root rigidbody
        Rigidbody rootRb = GetComponent<Rigidbody>();
        if (rootRb != null)
        {
            rootRb.isKinematic = true;
            rootRb.linearVelocity = Vector3.zero;
        }

        StartCoroutine(DieSequence());
    }

    private IEnumerator DieSequence()
    {
        Animator anim = GetComponent<Animator>();
        RagdollEnabler ragdoll = GetComponent<RagdollEnabler>();

        if (anim != null)
        {
            anim.enabled = true;
            anim.SetTrigger("Death");
        }

        yield return new WaitForSeconds(0.1f);

        if (ragdoll != null)
            ragdoll.EnableRagdoll();

        // Auto destroy after 3 seconds to keep scene clean
       
    }

    public override void InitVariables()
    {
        MaxHealth = 50;
        SetHealthTo(MaxHealth);
        isDead = false;
        damage = 10;
        attackSpeed = 1.5f;
        canAttack = true;
    }
}