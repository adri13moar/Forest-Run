using System.Collections;
using UnityEngine;

public class MoveObjectsFromHorizon : MonoBehaviour
{
    private PlayerControllerLateralScroll playerLateralScroll;
    private GameManager gameManagerScript;
    private Rigidbody objectRigidbody;
    private float verticalInput;
    [SerializeField] private float maxSpeed = 150f;
    [SerializeField] private float horizonSpeed = 50f;
    [SerializeField] private float maxHorizonSpeed = 200f;
    [SerializeField] private float modHorizonSpeed = 30f;
    [SerializeField] private float animalSpeedMod = 30f;
    [SerializeField] public bool isAnimal;

    public float GetHorizonSpeed()
    {
        return horizonSpeed;
    }

    public float GetModHorizonSpeed()
    {
        return modHorizonSpeed;
    }

    void Start()
    {
        objectRigidbody = GetComponent<Rigidbody>();
        GameObject playerObject = GameObject.FindWithTag("Player");
        playerLateralScroll = playerObject.GetComponent<PlayerControllerLateralScroll>();
        GameObject gameManagerObject = GameObject.Find("GameManager");
        gameManagerScript = gameManagerObject.GetComponent<GameManager>();
    }

    void Update()
    {
        GetStats();
    }

    void FixedUpdate()
    {
        if (!gameManagerScript.GetGameOver() && gameManagerScript.GetIsGameActive() || isAnimal)
        {
            MoveObject();
        }
    }

    void GetStats()
    {
        horizonSpeed = gameManagerScript.GetHorizonSpeed();
        modHorizonSpeed = gameManagerScript.GetModHorizonSpeed();
        verticalInput = Input.GetAxis("Vertical");
    }

    private void MoveObject()
    {
        Vector3 movement = UpdateSpeed() * Time.fixedDeltaTime * Vector3.left;
        objectRigidbody.MovePosition(transform.position + movement);
    }

    private float UpdateSpeed()
    {
        if (!isAnimal)
        {
            animalSpeedMod = 0;
        }
        float speedTotal = horizonSpeed + animalSpeedMod + (modHorizonSpeed * verticalInput);
        speedTotal = Mathf.Min(speedTotal, maxHorizonSpeed);

        if (verticalInput != 0)
        {
            return speedTotal;
        }
        else if (!gameManagerScript.GetIsGameActive() && isAnimal)
        {
            return animalSpeedMod;
        }
        else
        {
            return horizonSpeed + animalSpeedMod;
        }
    }
}
