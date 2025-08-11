using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControllerLateralScroll : MonoBehaviour
{
    private Rigidbody playerRb;
    private Collider playerCollider;
    [SerializeField] private AudioClip crashAudioClip;
    [SerializeField] private AudioClip powerupUpAudioClip;
    [SerializeField] private AudioClip powerupDownAudioClip;
    private AudioSource audioSource;
    [SerializeField] private ParticleSystem crashParticles;
    [SerializeField] private ParticleSystem powerupBombParticles;
    [SerializeField] private ParticleSystem collectPowerupParticles;
    [SerializeField] private AudioClip powerupBombAudioclip;
    [SerializeField] public ParticleSystem[] driftParticles;
    [SerializeField] public GameObject regularDirtParticles;
    [SerializeField] public GameObject driftDirtParticles;
    private bool isDrifting;
    [SerializeField] private float carSpeed;
    [SerializeField] private float carSpeedDriftMultiplier;
    private float rightLeftLimit = 12f;
    private float forwardBackwardLimit = 2f;
    private float forwardBackwardSpeed = 5f;
    [SerializeField] private float frontRotationLimit = 15f;
    [SerializeField] private float frontRotationSpeed;
    [SerializeField] private float topInclinationLimit;
    [SerializeField] private float topInclinationSpeed;
    private Vector3 startingPosition;
    private Quaternion startingRotation;
    private Vector3 indicatorPosition = new(-1f, +3f, 0f);
    [SerializeField] private GameObject invulnerabilityIndicator;
    private GameObject gameManagerObject;
    private GameManager gameManagerScript;
    private bool hasInvulnerability = false;
    private float invulnerabilityTime = 6f;
    private bool isCarDestroyed = false;
    public float fuelCurrent;
    private float fuelMax = 100f;
    private float fuelMinimToRecover = 50f;
    private float fuelEmptyIndicator = 5f;
    [SerializeField] private float fuelDrainRatePerSecond = 20f;
    [SerializeField] private float fuelRechargeRatePerSecond = 5f;
    [SerializeField] private int bombObstacelesToDestroy = 60;
    private bool hasBomb = false;
    private bool hasFuel = false;
    private bool isLeftLimit;
    private bool isRightLimit;

    public bool GetIsCarDestroyed()
    {
        return isCarDestroyed;
    }

    public float GetFuelCurrent()
    {
        return fuelCurrent;
    }

    public float GetFuelMax()
    {
        return fuelMax;
    }

    public bool GetHasBomb()
    {
        return hasBomb;
    }

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        audioSource = GetComponent<AudioSource>();

        gameManagerObject = GameObject.Find("GameManager");
        gameManagerScript = gameManagerObject.GetComponent<GameManager>();

        startingPosition = transform.position;
        startingRotation = transform.rotation;
    }

    void Update()
    {
        if (IsGameRunning())
        {
            isDrifting = IsCarDrifting();
            ManageFuel();
            PowerupBomb();
            DebugOptions();
        }
    }

    void FixedUpdate()
    {
        if (IsGameRunning())
        {
            MoveCar();
            RotateCar();
            CarDriftEffects();
        }
    }

    private bool IsGameRunning()
    {
        if (!gameManagerScript.GetGameOver() && gameManagerScript.GetIsGameActive())
        {
            return true;
        }
        else
            return false;
    }

    private bool IsCarMoving()
    {
        if (Math.Abs(Input.GetAxis("Horizontal")) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool IsCarDrifting()
    {
        if (hasFuel && IsCarMoving() && Input.GetKey(KeyCode.Space) && CheckLimitPositionZ())
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void MoveCar()
    {
        float inputHorizontal = -Input.GetAxis("Horizontal");
        float inputVertical = Input.GetAxis("Vertical");
        float targetX;
        float newZ = playerRb.position.z + inputHorizontal * GetSpeed() * Time.fixedDeltaTime;
        newZ = Mathf.Clamp(newZ, -rightLeftLimit, rightLeftLimit);

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
        {
            targetX = transform.position.x + inputVertical * forwardBackwardSpeed * Time.fixedDeltaTime;
        }
        else
        {
            targetX = Mathf.MoveTowards(playerRb.position.x, startingPosition.x, forwardBackwardSpeed / 2 * Time.fixedDeltaTime);
        }
        targetX = Mathf.Clamp(targetX, startingPosition.x - forwardBackwardLimit, startingPosition.x + forwardBackwardLimit);
        Vector3 newPosition = new(targetX, playerRb.position.y, newZ);
        playerRb.MovePosition(newPosition);
    }

    private void RotateCar()
    {
        float inputHorizontal = Input.GetAxis("Horizontal");
        Quaternion targetRotation;

        if (Mathf.Abs(inputHorizontal) > 0.01f && CheckLimitPositionZ())
        {
            float rotationAngle = startingRotation.eulerAngles.y + inputHorizontal * frontRotationLimit;
            float inclinationAngle = -inputHorizontal * 10f;
            targetRotation = Quaternion.Euler(0f, rotationAngle, inclinationAngle);
        }
        else
        {
            targetRotation = Quaternion.RotateTowards(transform.rotation, startingRotation, frontRotationSpeed * Time.fixedDeltaTime);
            transform.rotation = targetRotation;
            return;
        }
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, frontRotationSpeed * Time.fixedDeltaTime);
    }

    private bool CheckLimitPositionZ()
    {
        if (transform.position.z >= rightLeftLimit - 1f)
        {
            isLeftLimit = true;
            return false;
        }
        
        if (transform.position.z <= -rightLeftLimit + 1f)
        {
            isRightLimit = true;
            return false;
        }
        isLeftLimit = false;
        isRightLimit = false;
        return true;
    }

    private float GetSpeed()
    {
        float carSpeedTotal = carSpeed * carSpeedDriftMultiplier;
        if (isDrifting)
        {
            return carSpeedTotal;
        }
        else
        {
            return carSpeed;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (gameManagerScript.GetIsGameActive() && collision.gameObject.CompareTag("Obstacle") && !hasInvulnerability && !isCarDestroyed)
        {
            isCarDestroyed = true;
            driftDirtParticles.SetActive(false);
            CarDestroyEffects();
        }

        else if (collision.gameObject.CompareTag("Obstacle") && hasInvulnerability)
        {
            Destroy(collision.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        audioSource.PlayOneShot(powerupUpAudioClip);

        if (other.gameObject.CompareTag("Powerup_Fuel"))
        {
            CollectPowerupEffects(other, 5);
            fuelCurrent = fuelMax;
        }
        
        else if (other.gameObject.CompareTag("Powerup_Invulnerability"))
        {
            CollectPowerupEffects(other, 5);
            ActiveInvulnerability();
        }

        else if (other.gameObject.CompareTag("Powerup_Bomb"))
        {
            CollectPowerupEffects(other, 5);
            hasBomb = true;
        }
        Debug.Log("Powerup collected: " + other.tag);
    }

    private void CollectPowerupEffects(Collider collectible, int givenPoints)
    {
        gameManagerScript.GetScorePoints(givenPoints);
        collectPowerupParticles.Play();
        Destroy(collectible.gameObject);
    }

    private void ActiveInvulnerability()
    {
        hasInvulnerability = true;
        invulnerabilityIndicator.SetActive(true);
        playerCollider.enabled = false;
        StartCoroutine(InvulnerabilityCountDownRoutine());
    }

    IEnumerator InvulnerabilityCountDownRoutine()
    {
        yield return new WaitForSeconds(invulnerabilityTime);
        hasInvulnerability = false;
        invulnerabilityIndicator.SetActive(false);
        playerCollider.enabled = true;
        audioSource.PlayOneShot(powerupDownAudioClip);
    }

    private void ManageFuel()
    {
        if (fuelCurrent <= fuelEmptyIndicator)
        {
            hasFuel = false;
            
        }

        else if (!hasFuel && fuelCurrent > fuelMinimToRecover)
        {
            hasFuel = true;
        }

        if (isDrifting)
        {
            fuelCurrent -= fuelDrainRatePerSecond * Time.deltaTime;
        }
        else
        {
            fuelCurrent += fuelRechargeRatePerSecond * Time.deltaTime;
        }
        fuelCurrent = Math.Clamp(fuelCurrent, 0f, fuelMax);
    }

    private void PowerupBomb()
    {
        if (Input.GetKeyDown(KeyCode.F) && hasBomb)
        {
            audioSource.PlayOneShot(powerupBombAudioclip);
            powerupBombParticles.Play();

            GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
            int obstaclesToDesrtoy = Math.Min(bombObstacelesToDestroy, obstacles.Length);

            for (int i = 0; i < obstaclesToDesrtoy; i++)
            {
                Destroy(obstacles[i]);
            }
            hasBomb = false;
        }
    }

    private void CarDestroyEffects()
    {        
        audioSource.PlayOneShot(crashAudioClip);
        regularDirtParticles.SetActive(false);
        Instantiate(crashParticles, transform.position, crashParticles.transform.rotation);
    }

    void CarDriftEffects()
    {
        for (int i = 0; i < driftParticles.Length; i++)
        {

            if (isDrifting && !isCarDestroyed)
            {
                driftParticles[i].Play();
            }

            else if (driftParticles[i].isPlaying || isCarDestroyed)
            {
                driftParticles[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }

    void DebugOptions()
    {
        for (int i = 0; i < driftParticles.Length; i++)
        {
            Debug.DrawRay(driftParticles[i].transform.position, Vector3.up * 2f, Color.green);
        }
    }
    
}
