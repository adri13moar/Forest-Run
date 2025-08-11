using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

public class PlayerController : MonoBehaviour
{

    private Vector3 startingPosition;
    private quaternion startingRotation;
    public float maxSpeedModifier = 10f;
    public float carSpeed;
    public float carDeceleration;
    public float carSpeedDrift;
    private float carSpeedTotal;
    public float turnSpeed;
    private float turnSpeedTotal;
    public float turnSpeedDrift;
    public float jumpForce;
    private bool isOnGround = true;
    private bool isReseting = false;
    public bool gameOver = false;
    private Rigidbody playerRb;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        startingPosition = transform.position;
        startingRotation = transform.rotation;
    }

    void Update()
    {
        ResetPosition();
    }
    
    void FixedUpdate()
    {
        if (!isReseting && isOnGround && !gameOver) {
            MoveCar();
            Decelerate();
            LimitVelocity();
            DriftJump();
        }
    }

    private void MoveCar()
    {
        float goForward = Input.GetAxis("Vertical");
        float goTurn = Input.GetAxis("Horizontal");
        bool drift = Input.GetKey(KeyCode.Space);

        if (drift) {
            carSpeedTotal = carSpeedDrift;
            turnSpeedTotal = turnSpeedDrift;
        }

        else {
            carSpeedTotal = carSpeed;
            turnSpeedTotal = turnSpeed;
        }

        Vector3 force = goForward * carSpeedTotal * transform.forward;
        playerRb.AddForce(force, ForceMode.Acceleration);

        float turn = turnSpeedTotal * goTurn * goForward * Time.fixedDeltaTime;
        Quaternion turnOffset = Quaternion.Euler(0, turn, 0);
        playerRb.MoveRotation(playerRb.rotation * turnOffset);
    }

    private void Decelerate()
    {
        Vector3 horizontalVelocity = new(playerRb.linearVelocity.x, 0, playerRb.linearVelocity.z);
        if (Input.GetAxis("Vertical") == 0 && horizontalVelocity.magnitude > 0.1f)
        {
            Vector3 braking = -horizontalVelocity.normalized * carDeceleration;
            playerRb.AddForce(braking, ForceMode.Acceleration);
        }
    }

    private void LimitVelocity()
    {
        Vector3 horizontalVelocity = new(playerRb.linearVelocity.x, 0, playerRb.linearVelocity.z);
        if (horizontalVelocity.magnitude > maxSpeedModifier)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxSpeedModifier;
            playerRb.linearVelocity = new Vector3(horizontalVelocity.x, playerRb.linearVelocity.y, horizontalVelocity.z);
        }
    }      

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            isReseting = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = false;
        }
    }
    

    private void DriftJump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void ResetPosition()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            isReseting = true;
            playerRb.position = startingPosition;
            playerRb.rotation = startingRotation;
            playerRb.linearVelocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
        }        
    }
}
