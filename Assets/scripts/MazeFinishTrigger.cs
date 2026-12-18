using UnityEngine;

public class MazeFinishTrigger : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private MazeMinigameInteractable mazeMinigame;
    
    [Tooltip("Opcional: arrasta a bola para cá se quiseres ter a certeza que só ela ativa a meta.")]
    [SerializeField] private GameObject bola;

    [Header("Extra (Opcional)")]
    [Tooltip("Tempo de espera antes de a câmara voltar ao Player.")]
    [SerializeField] private float atrasoAntesDeSair = 0.5f;

    private bool concluido = false;

    private void OnTriggerEnter(Collider other)
    {
        if (concluido) return;

        // Verifica se foi a bola que tocou no trigger
        bool ehABola = (bola != null && other.gameObject == bola) || other.GetComponent<BallController>() != null;

        if (ehABola)
        {
            concluido = true;
            Invoke(nameof(FinalizarMinigame), atrasoAntesDeSair);
        }
    }

    private void FinalizarMinigame()
    {
        if (mazeMinigame != null)
        {
            mazeMinigame.ConcluirMinigame();
        }
    }
}