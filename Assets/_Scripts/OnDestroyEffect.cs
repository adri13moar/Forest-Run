using UnityEngine;

public class OnDestroyEffect : MonoBehaviour
{
    public GameObject onCollectEffect;

    void Start()
    {

    }

    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") {
            Instantiate(onCollectEffect, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
