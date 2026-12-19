using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [SerializeField] private float moveForce = 15f;
    [SerializeField] private float maxSpeed = 8f;

    private Rigidbody rb;
    private PlayerInputActions inputActions;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        
        inputActions.BallGameplay.Enable();
    }

    private void OnDisable()
    {
        
        inputActions.BallGameplay.Disable();
        moveInput = Vector2.zero;
    }

    private void Update()
    {
        
        moveInput = inputActions.BallGameplay.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        
        Vector3 forceDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        
        
        rb.AddForce(forceDirection * moveForce, ForceMode.Acceleration);

        
        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVelocity.magnitude > maxSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limitedVelocity.x, rb.linearVelocity.y, limitedVelocity.z);
        }
    }
}