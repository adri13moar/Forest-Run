using Unity.VisualScripting;
using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    private float outOfBoundsLimit = -40f;

    void Update()
    {
        if (gameObject.transform.position.x < outOfBoundsLimit) {
            Destroy(gameObject);
        }
    }
}
