using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [Tooltip("Força aplicada à bola. Ajusta conforme o Linear Damping do Rigidbody.")]
    [SerializeField] private float moveForce = 15f;
    
    [Tooltip("Velocidade máxima que a bola pode atingir.")]
    [SerializeField] private float maxSpeed = 8f;

    private Rigidbody rb;
    private PlayerInputActions inputActions;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Instancia o teu asset de inputs gerado automaticamente
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        // Ativa APENAS os controlos da bola (o mapa "Gameplay" do player fica desligado aqui)
        inputActions.BallGameplay.Enable();
    }

    private void OnDisable()
    {
        // Desativa os controlos e para o input quando saíres do minigame
        inputActions.BallGameplay.Disable();
        moveInput = Vector2.zero;
    }

    private void Update()
    {
        // Lê o input (WASD / Setas) a cada frame
        moveInput = inputActions.BallGameplay.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        // Aplica física sempre no FixedUpdate para movimento suave
        Vector3 forceDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        
        // ForceMode.Acceleration ignora a massa e dá uma resposta muito consistente
        rb.AddForce(forceDirection * moveForce, ForceMode.Acceleration);

        // Limita a velocidade máxima horizontal para a bola não ficar incontrolável
        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVelocity.magnitude > maxSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limitedVelocity.x, rb.linearVelocity.y, limitedVelocity.z);
        }
    }
}