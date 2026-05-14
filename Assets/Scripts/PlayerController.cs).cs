using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float forwardSpeed = 5f;
    public float sideSpeed = 8f;
    public float jumpForce = 7f;
    
    [Header("Налаштування прискорення")]
    public float boostSpeed = 12f;
    public float boostDuration = 3f; 
    private float normalSpeed;
    private float boostTimer = 0f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        normalSpeed = forwardSpeed; 
    }

    void Update()
    {
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);

        float moveX = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            moveX = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            moveX = 1f;

        transform.Translate(Vector3.right * moveX * sideSpeed * Time.deltaTime);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && boostTimer <= 0f)
        {
            boostTimer = boostDuration;
            forwardSpeed = boostSpeed;
        }

        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0f) forwardSpeed = normalSpeed;
        }

        if (transform.position.y < -5f)
        {
            ResetToStart();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Finish"))
        {
            Debug.Log("Вітаємо! Фініш досягнуто!");
            forwardSpeed = 0f;
            sideSpeed = 0f;
        }
    }

    public void ResetToStart()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero; 
        rb.angularVelocity = Vector3.zero;
        forwardSpeed = normalSpeed; 
    }
}