using System.Collections.Generic;
using UnityEngine;

public class TrackManager : MonoBehaviour
{
    public GameObject trackPrefab;
    public Transform playerTransform;
    
    public float segmentLength = 30f; 
    public int segmentsOnScreen = 5;  

    private List<GameObject> activeSegments = new List<GameObject>();
    private float spawnZ = 0f;

    void Start()
    {
        for (int i = 0; i < segmentsOnScreen; i++)
        {
            SpawnInitialSegment();
        }
    }

    void Update()
    {
        if (playerTransform.position.z - segmentLength > activeSegments[0].transform.position.z)
        {
            RecycleSegment();
        }
    }

    private void SpawnInitialSegment()
    {
        GameObject segment = Instantiate(trackPrefab, new Vector3(0, 0, spawnZ), Quaternion.identity);
        
        segment.GetComponent<TrackSegment>().GenerateObjects(); 
        
        activeSegments.Add(segment);
        spawnZ += segmentLength;
    }

    private void RecycleSegment()
    {
        GameObject oldestSegment = activeSegments[0];
        activeSegments.RemoveAt(0);
        oldestSegment.transform.position = new Vector3(0, 0, spawnZ);
        
        oldestSegment.GetComponent<TrackSegment>().GenerateObjects(); 
        
        activeSegments.Add(oldestSegment);
        spawnZ += segmentLength;
    }
}