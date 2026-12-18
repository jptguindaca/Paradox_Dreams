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
        
        Debug.Log("Nivel Completo");

        //aqui e onde metese  algo para trocar de cena ou apenas trocar para uma UI q queiras, tela de ganhar ou algo assim

        // Exemplo: _GameManager(ou outra cena).Instance ....;
    }
}