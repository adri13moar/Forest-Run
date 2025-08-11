using UnityEngine;

public class CameraFollowingPlayer : MonoBehaviour
{

    public GameObject player;
    private Vector3 cameraOffset = new Vector3(0, 3, -5);

    void Start()
    {
        
    }


    void Update()
    {
        transform.position = player.transform.position + cameraOffset;
    }
}
