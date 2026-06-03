using UnityEngine;

public class TrackSegment : MonoBehaviour
{
    [Header("Prefaby")]
    public GameObject obstaclePrefab;
    public GameObject resourcePrefab;

    [Header("Ustawienia")]
    public float[] lanePositions = { -3f, 0f, 3f };
    public float segmentLength = 30f;

    public void GenerateObjects()
    {
        foreach (Transform child in transform)
        {
            if (child.name != "Floor")
            {
                Destroy(child.gameObject);
            }
        }

        foreach (float laneX in lanePositions)
        {
            int randomRoll = Random.Range(0, 100);
            
            float randomZ = Random.Range(-10f, 10f); 
            
            Vector3 localSpawnPos = new Vector3(laneX, 1f, randomZ); 

            if (randomRoll < 20) 
            {
                SpawnObject(obstaclePrefab, localSpawnPos);
            }
            else if (randomRoll < 60) 
            {
                SpawnObject(resourcePrefab, localSpawnPos);
            }
        }
    }

    private void SpawnObject(GameObject prefab, Vector3 localPos)
    {
        GameObject newObj = Instantiate(prefab, transform);
        newObj.transform.localPosition = localPos;
    }
}