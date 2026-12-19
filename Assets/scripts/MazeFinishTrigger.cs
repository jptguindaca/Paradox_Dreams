using UnityEngine;

public class MazeFinishTrigger : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private MazeMinigameInteractable mazeMinigame;
    [SerializeField] private GameObject bola;

    [Header("Extra (Opcional)")]
    [SerializeField] private float atrasoAntesDeSair = 0.5f;

    private bool concluido = false;

    private void OnTriggerEnter(Collider other)
    {
        if (concluido) return;

        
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