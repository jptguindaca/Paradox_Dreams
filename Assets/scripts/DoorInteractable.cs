using UnityEngine;

public class DoorInteractable : MonoBehaviour
{
    [Header("Animação")]
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string triggerAbrir = "Abrir";

    [Header("Mensagem de Interação")]
    [SerializeField] private string mensagemInteracao = "Pressionar [E] para abrir a porta";

    private bool jaAbriu = false;

    public bool JaAbriu => jaAbriu;
    public string MensagemInteracao => mensagemInteracao;

    private void Awake()
    {
        if (doorAnimator == null) doorAnimator = GetComponent<Animator>();
    }

    public void AbrirPorta()
    {
        if (jaAbriu) return;
        jaAbriu = true;

        if (doorAnimator != null && !string.IsNullOrEmpty(triggerAbrir))
        {
            doorAnimator.SetTrigger(triggerAbrir);
        }
    }
}