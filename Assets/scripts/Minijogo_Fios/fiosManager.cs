using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class FiosManager : MonoBehaviour
{
    public static FiosManager Instance { get; private set; }

    [Header("Configuração do Puzzle")]
    public int FiosTotais = 4;
    public LayerMask wireLayer = ~0; // Por defeito deteta todas as layers

    private WireConnection selectedSource;
    private int connectedCount;

    public GameObject blockerToDestroy; // Objeto à frente da chave já instanciada
    public float destroyDelay = 0.25f;  // Pequena pausa opcional para ver o último fio ligar
    public UnityEvent Puzzle_Acabado;

    public UnityEvent FiosConnectados;
    private bool isCompleted;

    void Awake()
    {
       if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (Mouse.current == null || Camera.main == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        // 1. Detetar clique esquerdo do rato
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, wireLayer))
            {
                if (hit.collider.TryGetComponent(out WireConnection clickedWire))
                {
                    SelectWire(clickedWire);
                }
            }
        }

        // 2. Atualizar a linha temporária enquanto há um fio selecionado
        if (selectedSource != null)
        {
            selectedSource.UpdateTempLine(mousePos);
        }
    }

    private void CheckVictory()
    {
       if (isCompleted) return;

        if (connectedCount >= FiosTotais)
        {
            isCompleted = true;
            Debug.Log("Destruir");

            if (blockerToDestroy != null)
            {
                Destroy(blockerToDestroy, destroyDelay);
            }

            Puzzle_Acabado?.Invoke();
        }
    }
    public void SelectWire(WireConnection wire)
    {
        if (wire.isSource)
        {
            // Se já havia outro fio selecionado, cancela a linha anterior
            if (selectedSource != null && selectedSource != wire)
            {
                selectedSource.CancelConnection();
            }

            selectedSource = wire;
            Debug.Log("Origem selecionada: " + wire.color);
        }
        else if (selectedSource != null)
        {
            ValidateConnection(selectedSource, wire);
        }
    }

    private void ValidateConnection(WireConnection source, WireConnection target)
    {
        if (source.color == target.color)
        {
            source.ConfirmConnection(target);
            connectedCount++;
            selectedSource = null;
            FiosConnectados?.Invoke();

            Debug.Log($"Ligação correta ({connectedCount}/{FiosTotais})");

            CheckVictory();
        }
        else
        {
            Debug.Log("Cores diferentes! Ligação cancelada.");
            source.CancelConnection();
            selectedSource = null;
        }
    }
}