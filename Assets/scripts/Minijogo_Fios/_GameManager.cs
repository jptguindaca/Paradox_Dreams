using UnityEngine;

public class _GameManager : MonoBehaviour
{
    public static _GameManager Instance { get; private set; }

    [Header("Chave do Puzzle")]
    public GameObject keyWorldObject; // Ex.: chave que aparece/ativa na sala
    public bool hasPuzzleKey;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void OnWirePuzzleCompleted()
    {
        hasPuzzleKey = true;

        if (keyWorldObject != null)
        {
            keyWorldObject.SetActive(true);
        }

        // Aqui podes também adicionar ao InventoryManager se o teu jogo der a chave direto.
    }
}