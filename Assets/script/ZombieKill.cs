using UnityEngine;

/// <summary>
/// Attach this ONE script to all zombie types (zom_l, zom_m, zom_s).
/// Set the ZombieType in the Inspector for each zombie.
/// Make sure your car is tagged "Player".
/// </summary>
public class ZombieKill : MonoBehaviour
{
    public enum Type { Small, Medium, Large }

    [Tooltip("Set this per zombie: Small = zom_s, Medium = zom_m, Large = zom_l")]
    public Type zombieType = Type.Medium;

    [Tooltip("Tag on your car GameObject")]
    public string carTag = "Player";

    [Tooltip("Optional death effect prefab")]
    public GameObject deathEffectPrefab;

    private bool isDead = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;
        if (!collision.gameObject.CompareTag(carTag)) return;

        PrometeoCarController car = collision.gameObject.GetComponent<PrometeoCarController>();

        float minSpeed = zombieType == Type.Large  ? 20f :
                         zombieType == Type.Medium ? 10f : 3f;

        if (car != null && car.carSpeed < minSpeed) return;

        int points     = zombieType == Type.Large  ? 30  :
                         zombieType == Type.Medium ? 20  : 10;

        isDead = true;

        if (deathEffectPrefab != null)
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(points);

        Destroy(gameObject);
    }
}