using UnityEngine;

/*
 * RoverController
 * Controls player movement for the alien rover using
 * RigidBody based physics and keyboard input
 */
 
public class RoverController : MonoBehaviour
{
    private Rigidbody rb;

    // control acceleration
    [SerializeField]
    private float moveForce = 40f;

    // controls how quickly the rover turns
    [SerializeField]
    private float turnTorque = 100f;

    // used to reset position
    private Vector3 startPosition;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        // lower center of mass to improve stability on bumpy terrain
        rb.centerOfMass = new Vector3(0, -0.5f, 0);

        // keep track of position for respawning
        startPosition = transform.position;
    }

    private void Update()
    {
        // respawn in case rover falls off map
        if (transform.position.y < -10f)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            transform.position = startPosition;
        }
    }

    private void FixedUpdate()
    {
        float moveInput = 0f;
        float turnInput = 0f;

        // Move forward
        if (Input.GetKey(KeyCode.W))
            moveInput = 1f;

        // Move reverse
        if (Input.GetKey(KeyCode.S))
            moveInput = -1f;

        // move right
        if (Input.GetKey(KeyCode.A))
            turnInput = -1f;

        // Move left
        if (Input.GetKey(KeyCode.D))
            turnInput = 1f;

        // move rover using rigidbody physics
        rb.AddForce(transform.forward * moveInput * moveForce);

        // rotate around Y axis
        transform.Rotate(Vector3.up * turnInput * turnTorque * Time.fixedDeltaTime);
    }
}