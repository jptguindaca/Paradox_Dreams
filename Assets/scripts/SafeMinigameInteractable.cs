using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using NavKeypad;

public class SafeMinigameInteractable : MonoBehaviour
{
    [Header("Código do Cofre")]
    [SerializeField] private int codigoDoCofre = 1234;
    [SerializeField] private int maxDigitos = 4;

    [Header("Referências da Câmara")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform pontoCamaraCofre;
    [SerializeField] private float velocidadeTransicao = 3f;

    [Header("Referências do Player")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("Referências do Cofre")]
    [SerializeField] private Keypad keypad;
    [SerializeField] private Animator safeAnimator;
    [SerializeField] private string triggerAbrir = "Abrir";
    [SerializeField] private float atrasoAoAcertar = 0.8f;

    [Header("Interface (UI)")]
    [SerializeField] private GameObject uiInventario;
    [SerializeField] private GameObject uiCursorMira;
    [SerializeField] private GameObject uiAvisoSair;

    private bool aInteragir = false;
    private bool emTransicao = false;
    private bool desbloqueado = false;

    public bool EstaDesbloqueado => desbloqueado;

    private Vector3 posOriginalCamara;
    private Quaternion rotOriginalCamara;
    private Transform parentOriginalCamara;

    private void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (uiAvisoSair != null) uiAvisoSair.SetActive(false);

        if (keypad != null)
        {
            keypad.SetCombo(codigoDoCofre, maxDigitos);
            keypad.OnAccessGranted.AddListener(AoAcertarCodigo);
        }
    }

    private void OnDestroy()
    {
        if (keypad != null)
        {
            keypad.OnAccessGranted.RemoveListener(AoAcertarCodigo);
        }
    }

    private void Update()
    {
        if (!aInteragir || emTransicao) return;

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SairDoCofre();
            return;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, 5f))
            {
                KeypadButton botao = hit.collider.GetComponent<KeypadButton>();
                if (botao != null)
                {
                    botao.PressButton();
                }
            }
        }
    }

    public void EntrarNoCofre()
    {
        if (desbloqueado || aInteragir || emTransicao) return;
        StartCoroutine(RotinaEntrar());
    }

    public void SairDoCofre()
    {
        if (!aInteragir || emTransicao) return;

        if (!desbloqueado && keypad != null)
        {
            keypad.ClearInput();
        }

        StartCoroutine(RotinaSair());
    }

    private void AoAcertarCodigo()
    {
        if (desbloqueado) return;
        desbloqueado = true;

        if (safeAnimator != null && !string.IsNullOrEmpty(triggerAbrir))
        {
            safeAnimator.SetTrigger(triggerAbrir);
        }

        Invoke(nameof(SairDoCofre), atrasoAoAcertar);
    }

    private IEnumerator RotinaEntrar()
    {
        emTransicao = true;

        if (uiInventario != null) uiInventario.SetActive(false);
        if (uiCursorMira != null) uiCursorMira.SetActive(false);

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

            mainCamera.transform.position = Vector3.Lerp(posInicio, pontoCamaraCofre.position, smoothT);
            mainCamera.transform.rotation = Quaternion.Slerp(rotInicio, pontoCamaraCofre.rotation, smoothT);
            yield return null;
        }

        if (uiAvisoSair != null) uiAvisoSair.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        aInteragir = true;
        emTransicao = false;
    }

    private IEnumerator RotinaSair()
    {
        emTransicao = true;
        aInteragir = false;

        if (uiAvisoSair != null) uiAvisoSair.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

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

        if (uiInventario != null) uiInventario.SetActive(true);
        if (uiCursorMira != null) uiCursorMira.SetActive(true);

        emTransicao = false;
    }
}