using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("Zombie Prefabs")]
    [SerializeField] private GameObject zom_L;
    [SerializeField] private GameObject zom_M;
    [SerializeField] private GameObject zom_S;

    [Header("Spawn Intervals")]
    [SerializeField] private float L_Interval = 5f;
    [SerializeField] private float M_Interval = 5f;
    [SerializeField] private float S_Interval = 5f;

    [Header("Max Zombies Per Category")]
    [SerializeField] private int L_Max = 5;
    [SerializeField] private int M_Max = 10;
    [SerializeField] private int S_Max = 15;

    [Header("Camera Spawn Settings")]
    [Tooltip("How far outside the camera edge zombies spawn")]
    [SerializeField] private float spawnPadding = 3f;
    [Tooltip("Leave empty to use Camera.main (Cinemachine brain)")]
    [SerializeField] private Camera spawnCamera;
    [Tooltip("Y position zombies spawn at (ground level)")]
    [SerializeField] private float groundY = 0f;

    // Current live counts per category
    private int L_Count = 0;
    private int M_Count = 0;
    private int S_Count = 0;

    private void Start()
    {
        if (spawnCamera == null)
            spawnCamera = Camera.main;

        if (spawnCamera == null)
        {
            Debug.LogError("Spawner: No camera found!");
            return;
        }

        StartCoroutine(SpawnLoop(L_Interval, zom_L, () => L_Count, (v) => L_Count = v, () => L_Max));
        StartCoroutine(SpawnLoop(M_Interval, zom_M, () => M_Count, (v) => M_Count = v, () => M_Max));
        StartCoroutine(SpawnLoop(S_Interval, zom_S, () => S_Count, (v) => S_Count = v, () => S_Max));
    }

    private IEnumerator SpawnLoop(
        float interval,
        GameObject prefab,
        System.Func<int> getCount,
        System.Action<int> setCount,
        System.Func<int> getMax)
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            if (prefab == null) continue;

            // Only spawn if under the limit for this category
            if (getCount() >= getMax())
            {
                if (Application.isEditor)
                    Debug.Log($"Spawner: {prefab.name} at max ({getMax()}), skipping.");
                continue;
            }

            Vector3 spawnPos = GetSpawnPositionOutsideCamera();
            GameObject zombie = Instantiate(prefab, spawnPos, Quaternion.identity);
            setCount(getCount() + 1);

            // Watch for death to decrement count
            StartCoroutine(WaitForDeath(zombie, getCount, setCount));
        }
    }

    private IEnumerator WaitForDeath(
        GameObject zombie,
        System.Func<int> getCount,
        System.Action<int> setCount)
    {
        ZombieStats stats = zombie.GetComponent<ZombieStats>();
        if (stats == null) yield break;

        while (stats != null && !stats.isDead)
            yield return new WaitForSeconds(0.5f);

        setCount(Mathf.Max(0, getCount() - 1));
    }

    private Vector3 GetSpawnPositionOutsideCamera()
    {
        Vector3[] corners = GetCameraGroundCorners();

        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;

        foreach (Vector3 c in corners)
        {
            if (c.x < minX) minX = c.x;
            if (c.x > maxX) maxX = c.x;
            if (c.z < minZ) minZ = c.z;
            if (c.z > maxZ) maxZ = c.z;
        }

        minX -= spawnPadding;
        maxX += spawnPadding;
        minZ -= spawnPadding;
        maxZ += spawnPadding;

        int side = Random.Range(0, 4);
        float x, z;

        switch (side)
        {
            case 0: x = Random.Range(minX, maxX); z = maxZ; break;
            case 1: x = Random.Range(minX, maxX); z = minZ; break;
            case 2: x = minX; z = Random.Range(minZ, maxZ); break;
            default: x = maxX; z = Random.Range(minZ, maxZ); break;
        }

        Vector3 spawnPos = new Vector3(x, groundY, z);

        UnityEngine.AI.NavMeshHit hit;
        if (UnityEngine.AI.NavMesh.SamplePosition(spawnPos, out hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
            spawnPos = hit.position;

        return spawnPos;
    }

    private Vector3[] GetCameraGroundCorners()
    {
        Vector3[] viewportCorners = new Vector3[]
        {
            new Vector3(0, 0, spawnCamera.nearClipPlane),
            new Vector3(1, 0, spawnCamera.nearClipPlane),
            new Vector3(0, 1, spawnCamera.nearClipPlane),
            new Vector3(1, 1, spawnCamera.nearClipPlane)
        };

        Vector3[] groundCorners = new Vector3[4];
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, groundY, 0));

        for (int i = 0; i < 4; i++)
        {
            Ray ray = spawnCamera.ViewportPointToRay(viewportCorners[i]);
            float distance;
            if (groundPlane.Raycast(ray, out distance))
                groundCorners[i] = ray.GetPoint(distance);
            else
                groundCorners[i] = spawnCamera.transform.position;
        }

        return groundCorners;
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || spawnCamera == null) return;

        Vector3[] corners = GetCameraGroundCorners();

        Gizmos.color = Color.red;
        Gizmos.DrawLine(corners[0], corners[1]);
        Gizmos.DrawLine(corners[1], corners[3]);
        Gizmos.DrawLine(corners[3], corners[2]);
        Gizmos.DrawLine(corners[2], corners[0]);
    }
}