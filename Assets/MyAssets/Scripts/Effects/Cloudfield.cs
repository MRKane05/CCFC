using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cloudfield : MonoBehaviour {
	public List<GameObject> cloudPrefabs = new List<GameObject>();
	public List<GameObject> spawnedClouds = new List<GameObject>();

	public Vector3 cloudFieldSpan = new Vector3(500, 100, 500); //This goes in both directions


    public int spawnCount = 20;
    public float minDistance = 20.0f;
    public int maxAttemptsPerPoint = 30;

    private List<Vector3> spawnedPositions = new List<Vector3>();

    void Start()
    {
        SpawnObjects();
    }

    void SpawnObjects()
    {
        spawnedPositions.Clear();
        // Use squared distance to avoid expensive square root math in loops
        float minDistanceSqr = minDistance * minDistance;

        for (int i = 0; i < spawnCount; i++)
        {
            bool validPositionFound = false;

            for (int attempt = 0; attempt < maxAttemptsPerPoint; attempt++)
            {
                Vector3 candidate = GetRandomPointInArea();

                if (IsPositionValid(candidate, minDistanceSqr))
                {
                    spawnedPositions.Add(candidate);
                    GameObject newCloud = Instantiate(cloudPrefabs[Random.RandomRange(0, cloudPrefabs.Count)], candidate, Quaternion.identity);
                    newCloud.transform.SetParent(transform);
                    if (Random.value > 0.5f)
                    {
                        newCloud.transform.eulerAngles = new Vector3(0, 180, 0);
                    }
                    newCloud.isStatic = true;
                    validPositionFound = true;
                    newCloud.isStatic = true; //So that this won't take it's pound of flesh
                    break;
                }
            }

            if (!validPositionFound)
            {
                Debug.LogWarning("Could not find a valid spot after max attempts. Stopping early.");
                break;
            }
        }
    }

    Vector3 GetRandomPointInArea()
    {
        float x = Random.Range(-cloudFieldSpan.x, cloudFieldSpan.x);
        float y = Random.Range(-cloudFieldSpan.y, cloudFieldSpan.y);
        float z = Random.Range(-cloudFieldSpan.z, cloudFieldSpan.z);
        return transform.position + new Vector3(x, y, z);
    }

    bool IsPositionValid(Vector3 candidate, float minDistanceSqr)
    {
        foreach (Vector3 pos in spawnedPositions)
        {
            if ((candidate - pos).sqrMagnitude < minDistanceSqr)
            {
                return false;
            }
        }
        return true;
    }

    // Visualize the spawn area in the Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(cloudFieldSpan.x*2f, cloudFieldSpan.y*2f, cloudFieldSpan.z*2f));
    }
}