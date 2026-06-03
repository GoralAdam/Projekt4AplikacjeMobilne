using UnityEngine;

public class RunnerCamera : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 5, -8); 

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 newPosition = new Vector3(0, player.position.y + offset.y, player.position.z + offset.z);
            transform.position = newPosition;
        }
    }
}