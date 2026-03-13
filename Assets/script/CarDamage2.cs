using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Attach to car root. Uses OverlapBox every frame to detect zombies —
/// bypasses all OnCollisionEnter/OnTriggerEnter issues entirely.
/// </summary>
public class CarDamage2 : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private float minimumSpeedToDamage = 2f;
    [SerializeField] private float maximumSpeedReference = 20f;
    [SerializeField] private int minimumDamage = 10;
    [SerializeField] private int maximumDamage = 100;

    [Header("Ragdoll Force")]
    [SerializeField] private float ragdollForceMultiplier = 3f; // REDUCED from 8
    [SerializeField] private float maxRagdollForce = 15f; // NEW: cap the force

    [Header("Overlap Box Settings")]
    [SerializeField] private Vector3 boxSize = new Vector3(2f, 1.2f, 4.8f);
    [SerializeField] private Vector3 boxOffset = new Vector3(0f, 0.8f, 0f);
    [SerializeField] private LayerMask zombieLayer;

    [Header("Surrounded Detection")]
    [SerializeField] private bool enableSurroundedCheck = true;
    [SerializeField] private float surroundedCheckRadius = 4f;
    [SerializeField] private int surroundedZombieThreshold = 5;
    [SerializeField] private float stuckSpeedThreshold = 0.5f;
    [SerializeField] private float stuckTimeRequired = 3f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;
    [SerializeField] private bool showGizmos = true;

    private Rigidbody carRigidbody;
    private Dictionary<ZombieStats, float> recentlyHit = new Dictionary<ZombieStats, float>();
    private float hitCooldown = 1f;

    // Surrounded tracking
    private float timeStuck = 0f;
    private bool hasTriggeredGameOver = false;

    private void Awake()
    {
        carRigidbody = GetComponent<Rigidbody>();
        if (carRigidbody == null)
            Debug.LogWarning("CarDamageDealer: No Rigidbody on car root!");
    }

    private void FixedUpdate()
    {
        float speed = carRigidbody != null ? carRigidbody.linearVelocity.magnitude : 0f;
        
        // Check if car is surrounded
        if (enableSurroundedCheck && !hasTriggeredGameOver)
            CheckIfSurrounded(speed);

        if (speed < minimumSpeedToDamage) return;

        // Find all colliders in the car's box area
        Vector3 worldCenter = transform.TransformPoint(boxOffset);
        Collider[] hits = Physics.OverlapBox(worldCenter, boxSize / 2f, transform.rotation, zombieLayer);

        foreach (Collider hit in hits)
        {
            ZombieStats zombie = hit.GetComponentInParent<ZombieStats>();
            if (zombie == null) zombie = hit.GetComponent<ZombieStats>();
            if (zombie == null) continue;
            if (zombie.isDead) continue;

            // Cooldown check
            if (recentlyHit.ContainsKey(zombie) && Time.time < recentlyHit[zombie]) continue;
            recentlyHit[zombie] = Time.time + hitCooldown;

            // Calculate damage based on speed
            float speedFraction = Mathf.Clamp01(
                (speed - minimumSpeedToDamage) / (maximumSpeedReference - minimumSpeedToDamage)
            );
            int damage = Mathf.RoundToInt(Mathf.Lerp(minimumDamage, maximumDamage, speedFraction));

            if (showDebugLogs)
                Debug.Log($"CarDamageDealer: Hit {zombie.name} at {speed:F1} m/s for {damage} damage");

            bool wasAlive = !zombie.isDead;
            zombie.TakeDamage(damage);

            if (wasAlive && zombie.isDead)
                StartCoroutine(ApplyRagdollForce(zombie, speed));
        }
    }

    private void CheckIfSurrounded(float currentSpeed)
    {
        // Count alive zombies near the car
        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, surroundedCheckRadius, zombieLayer);
        int aliveZombiesNearby = 0;

        foreach (Collider col in nearbyColliders)
        {
            ZombieStats zombie = col.GetComponentInParent<ZombieStats>();
            if (zombie == null) zombie = col.GetComponent<ZombieStats>();
            if (zombie != null && !zombie.isDead)
                aliveZombiesNearby++;
        }

        // Car is stuck if it's moving slowly and surrounded by many zombies
        if (aliveZombiesNearby >= surroundedZombieThreshold && currentSpeed < stuckSpeedThreshold)
        {
            timeStuck += Time.fixedDeltaTime;

            if (showDebugLogs)
                Debug.Log($"Car surrounded by {aliveZombiesNearby} zombies! Stuck for {timeStuck:F1}s");

            if (timeStuck >= stuckTimeRequired)
            {
                hasTriggeredGameOver = true;
                TriggerGameOver();
            }
        }
        else
        {
            timeStuck = 0f; // Reset if car escapes
        }
    }

    private void TriggerGameOver()
    {
        if (showDebugLogs)
            Debug.Log("CAR SURROUNDED - GAME OVER!");

        if (GameManager.Instance != null)
            GameManager.Instance.OnCarSurrounded();
    }

    private IEnumerator ApplyRagdollForce(ZombieStats zombie, float carSpeed)
    {
        // Wait for ragdoll to activate
        yield return new WaitForSeconds(0.15f);

        RagdollEnabler ragdoll = zombie.GetComponent<RagdollEnabler>();
        if (ragdoll == null || ragdoll.Rigidbodies == null) yield break;

        // Calculate force based on car speed, but clamp it
        Vector3 baseForce = carRigidbody != null
            ? carRigidbody.linearVelocity.normalized * carSpeed * ragdollForceMultiplier
            : transform.forward * ragdollForceMultiplier * 3f;

        // Clamp the force magnitude
        baseForce = Vector3.ClampMagnitude(baseForce, maxRagdollForce);

        // Add slight upward component for realistic tumbling
        Vector3 finalForce = baseForce + Vector3.up * 2f;

        // Apply to ragdoll parts
        foreach (Rigidbody rb in ragdoll.Rigidbodies)
        {
            if (rb != null && !rb.isKinematic)
            {
                rb.AddForce(finalForce, ForceMode.VelocityChange);
                
                // CRITICAL: Immediately clamp velocity after applying force
                rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, ragdoll.maxRagdollVelocity);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        // Draw damage detection box
        Gizmos.color = new Color(1f, 0f, 0f, 0.4f);
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(
            transform.TransformPoint(boxOffset),
            transform.rotation,
            Vector3.one
        );
        Gizmos.DrawCube(Vector3.zero, boxSize);
        Gizmos.matrix = oldMatrix;

        // Draw surrounded detection sphere
        if (enableSurroundedCheck)
        {
            Gizmos.color = new Color(1f, 1f, 0f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, surroundedCheckRadius);
        }
    }
}