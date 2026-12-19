using TMPro;
using UnityEngine;

public class _GameManager : MonoBehaviour
{
    public static _GameManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private TMP_Text mensagemVitoria;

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

        if (mensagemVitoria == null)
        {
            Debug.LogError("A mensagem de vitória não está associada no Inspector.", this);
            return;
        }

        mensagemVitoria.text = "Vitoria";
        mensagemVitoria.gameObject.SetActive(true);
    }
}