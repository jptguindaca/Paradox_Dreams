using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MazeMinigameInteractable : MonoBehaviour
{
    [Header("Referências da Câmara")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform pontoCamaraLabirinto;
    [SerializeField] private float velocidadeTransicao = 3f;

    [Header("Referências do Player")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("Referências da Bola")]
    [SerializeField] private BallController ballController;

    [Header("Interface (UI)")]
    [Tooltip("Arrasta o painel/GameObject da hotbar ou do inventário que queres esconder.")]
    [SerializeField] private GameObject uiInventario;
    [Tooltip("Arrasta o texto/painel com a indicação [ESC] para sair.")]
    [SerializeField] private GameObject uiAvisoSair;
    [SerializeField] private GameObject uiComandos;
    [SerializeField] private GameObject crosshairUI;

    [SerializeField] private GameObject objetoAposConclusao;

    private bool aJogarMinigame = false;
    private bool emTransicao = false;

    private Vector3 posOriginalCamara;
    private Quaternion rotOriginalCamara;
    private Transform parentOriginalCamara;

    private bool minigameConcluido = false;
    public bool EstaConcluido => minigameConcluido;

    private void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (ballController != null) ballController.enabled = false;

        // Garante o estado inicial correto da UI
        if (uiInventario != null) uiInventario.SetActive(true);
        if (crosshairUI != null) crosshairUI.SetActive(true);
        if (uiComandos != null) uiComandos.SetActive(false);
        if (uiAvisoSair != null) uiAvisoSair.SetActive(false);
        if (objetoAposConclusao != null) objetoAposConclusao.SetActive(false);
    }

    private void Update()
    {
        if (aJogarMinigame && !emTransicao && Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                SairDoMinigame();
            }
        }
    }

    public void EntrarNoMinigame()
    {
        if (minigameConcluido || aJogarMinigame || emTransicao) return;
    StartCoroutine(RotinaEntrar());
    }

    public void SairDoMinigame()
    {
        if (!aJogarMinigame || emTransicao) return;
        StartCoroutine(RotinaSair());
    }

    public void ConcluirMinigame()
    {
        if (minigameConcluido) return;
        minigameConcluido = true;
        if (objetoAposConclusao != null) objetoAposConclusao.SetActive(true);
        SairDoMinigame();

    }

    private IEnumerator RotinaEntrar()
    {
        emTransicao = true;

        // Esconde o inventário assim que começa a transição
        if (uiInventario != null) uiInventario.SetActive(false);

        parentOriginalCamara = mainCamera.transform.parent;
        posOriginalCamara = mainCamera.transform.localPosition;
        rotOriginalCamara = mainCamera.transform.localRotation;

        if (playerMovement != null) playerMovement.enabled = false;
        if (mouseLook != null) mouseLook.enabled = false;
        if (playerInteraction != null) playerInteraction.enabled = false;

        mainCamera.transform.SetParent(null);

        Vector3 posInicio = mainCamera.transform.position;
        Quaternion rotInicio = mainCamera.transform.rotation;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * velocidadeTransicao;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position = Vector3.Lerp(posInicio, pontoCamaraLabirinto.position, smoothT);
            mainCamera.transform.rotation = Quaternion.Slerp(rotInicio, pontoCamaraLabirinto.rotation, smoothT);
            yield return null;
        }

        if (ballController != null) ballController.enabled = true;

        // Mostra o aviso de como sair quando a câmara chega ao labirinto
        if (uiAvisoSair != null) uiAvisoSair.SetActive(true);
        if (uiComandos != null) uiComandos.SetActive(true);
        if (crosshairUI != null) crosshairUI.SetActive(false);

        aJogarMinigame = true;
        emTransicao = false;
    }

    private IEnumerator RotinaSair()
    {
        emTransicao = true;
        aJogarMinigame = false;

        if (ballController != null) ballController.enabled = false;

        // Esconde o aviso de sair
        if (uiAvisoSair != null) uiAvisoSair.SetActive(false);

        Vector3 posInicioWorld = mainCamera.transform.position;
        Quaternion rotInicioWorld = mainCamera.transform.rotation;

        mainCamera.transform.SetParent(parentOriginalCamara);

        Vector3 posDestinoWorld = parentOriginalCamara != null ? parentOriginalCamara.TransformPoint(posOriginalCamara) : posOriginalCamara;
        Quaternion rotDestinoWorld = parentOriginalCamara != null ? parentOriginalCamara.rotation * rotOriginalCamara : rotOriginalCamara;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * velocidadeTransicao;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position = Vector3.Lerp(posInicioWorld, posDestinoWorld, smoothT);
            mainCamera.transform.rotation = Quaternion.Slerp(rotInicioWorld, rotDestinoWorld, smoothT);
            yield return null;
        }

        mainCamera.transform.localPosition = posOriginalCamara;
        mainCamera.transform.localRotation = rotOriginalCamara;

        if (playerMovement != null) playerMovement.enabled = true;
        if (mouseLook != null) mouseLook.enabled = true;
        if (playerInteraction != null) playerInteraction.enabled = true;

        // Volta a mostrar o inventário quando regressas ao Player
        if (uiInventario != null) uiInventario.SetActive(true);
        if (uiComandos != null) uiComandos.SetActive(false);
        if (crosshairUI != null) crosshairUI.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        emTransicao = false;
    }
}