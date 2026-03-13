using UnityEngine;

/// <summary>
/// Attach this to your car GameObject.
/// Deals damage to zombies on collision, scaled by the car's speed.
/// Works with both OnCollisionEnter and OnTriggerEnter.
/// Requires a Rigidbody on the car.
/// </summary>
public class CarDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [Tooltip("Minimum speed (m/s) required to deal any damage to a zombie.")]
    [SerializeField] private float minimumSpeedToDamage = 2f;

    [Tooltip("At this speed (m/s) the car deals maximumDamage.")]
    [SerializeField] private float maximumSpeedReference = 20f;

    [Tooltip("Damage dealt at minimumSpeedToDamage.")]
    [SerializeField] private int minimumDamage = 10;

    [Tooltip("Damage dealt at maximumSpeedReference or above.")]
    [SerializeField] private int maximumDamage = 100;

    [Header("Ragdoll Force")]
    [Tooltip("Force applied to the zombie ragdoll rigidbodies on death impact.")]
    [SerializeField] private float ragdollForceMultiplier = 8f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private Rigidbody carRigidbody;

    private void Awake()
    {
        carRigidbody = GetComponent<Rigidbody>();
        if (carRigidbody == null)
            Debug.LogWarning("CarDamageDealer: No Rigidbody found on car!");

        // Force continuous collision detection to prevent tunneling at high speed
        if (carRigidbody != null)
            carRigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    // --- Standard collision (non-trigger colliders) ---
    private void OnCollisionEnter(Collision collision)
    {
        if (showDebugLogs)
            Debug.Log($"Car collision with: {collision.gameObject.name}");

        ZombieStats zombie = GetZombieFromObject(collision.gameObject);
        if (zombie == null) return;

        HandleHit(zombie, collision.relativeVelocity);
    }

    // --- Trigger fallback (if zombie collider is set to isTrigger) ---
    private void OnTriggerEnter(Collider other)
    {
        if (showDebugLogs)
            Debug.Log($"Car trigger with: {other.gameObject.name}");

        ZombieStats zombie = GetZombieFromObject(other.gameObject);
        if (zombie == null) return;

        Vector3 impactVelocity = carRigidbody != null ? carRigidbody.linearVelocity : Vector3.zero;
        HandleHit(zombie, impactVelocity);
    }

    private ZombieStats GetZombieFromObject(GameObject obj)
    {
        // Search on the object itself, its parent, and children
        ZombieStats zombie = obj.GetComponent<ZombieStats>();
        if (zombie == null) zombie = obj.GetComponentInParent<ZombieStats>();
        if (zombie == null) zombie = obj.GetComponentInChildren<ZombieStats>();
        return zombie;
    }

    private void HandleHit(ZombieStats zombie, Vector3 impactVelocity)
    {
        if (zombie.isDead) return;

        float speed = carRigidbody != null ? carRigidbody.linearVelocity.magnitude : impactVelocity.magnitude;

        if (speed < minimumSpeedToDamage)
        {
            if (showDebugLogs)
                Debug.Log($"Car too slow ({speed:F1} m/s) to damage zombie.");
            return;
        }

        float speedFraction = Mathf.Clamp01(
            (speed - minimumSpeedToDamage) / (maximumSpeedReference - minimumSpeedToDamage)
        );
        int damage = Mathf.RoundToInt(Mathf.Lerp(minimumDamage, maximumDamage, speedFraction));

        if (showDebugLogs)
            Debug.Log($"Car hit zombie at {speed:F1} m/s -> dealing {damage} damage.");

        bool wasAlreadyDead = zombie.isDead;
        zombie.TakeDamage(damage);

        if (!wasAlreadyDead && zombie.isDead)
        {
            StartCoroutine(ApplyRagdollForce(zombie, impactVelocity));
        }
    }

    private System.Collections.IEnumerator ApplyRagdollForce(ZombieStats zombie, Vector3 impactVelocity)
    {
        // Wait for death animation + ragdoll enable (matches 1.5f in ZombieStats.DieSequence)
        yield return new WaitForSeconds(1.6f);

        RagdollEnabler ragdollEnabler = zombie.GetComponent<RagdollEnabler>();
        if (ragdollEnabler == null) yield break;

        Vector3 force = impactVelocity * ragdollForceMultiplier;

        foreach (Rigidbody rb in ragdollEnabler.Rigidbodies)
        {
            if (rb != null)
                rb.AddForce(force, ForceMode.Impulse);
        }
    }
}