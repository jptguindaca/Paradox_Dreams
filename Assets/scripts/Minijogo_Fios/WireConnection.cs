using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WireConnection : MonoBehaviour
{
    public enum WireColor { Vermelho, Azul, Verde, Amarelo }
    public WireColor color;
    public bool isSource;

    [Header("Visual da Linha")]
    public Material lineMaterial; // Ex.: material com Sprites/Default ou Unlit compatível com URP

    private LineRenderer lineRenderer;
    private Collider wireCollider;
    private MaterialPropertyBlock propBlock;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    void Awake()
    {
        wireCollider = GetComponent<Collider>();
        propBlock = new MaterialPropertyBlock();

        if (isSource)
        {
            lineRenderer = GetComponent<LineRenderer>();
            if (lineRenderer == null)
            {
                lineRenderer = gameObject.AddComponent<LineRenderer>();
            }

            lineRenderer.startWidth = 0.05f;
            lineRenderer.endWidth = 0.05f;
            lineRenderer.positionCount = 2;
            lineRenderer.useWorldSpace = true;
            lineRenderer.enabled = false;

            if (lineMaterial != null)
            {
                lineRenderer.sharedMaterial = lineMaterial;
            }

            ApplyWireColor();
        }
    }

    void OnValidate()
    {
        if (!isSource) return;

        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer != null)
        {
            if (lineMaterial != null)
                lineRenderer.sharedMaterial = lineMaterial;

            ApplyWireColor();
        }
    }

    public Color GetUnityColor()
    {
        return color switch
        {
            WireColor.Vermelho => Color.red,
            WireColor.Azul     => Color.blue,
            WireColor.Verde    => Color.green,
            WireColor.Amarelo  => Color.yellow,
            _                  => Color.white
        };
    }

    public void ApplyWireColor()
    {
        if (lineRenderer == null) return;

        Color c = GetUnityColor();

        // 1. Cor nas pontas do LineRenderer
        lineRenderer.startColor = c;
        lineRenderer.endColor = c;

        // 2. Garante cor também em shaders URP que usem _BaseColor / _Color via PropertyBlock
        if (propBlock == null)
            propBlock = new MaterialPropertyBlock();

        lineRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(BaseColorId, c);
        propBlock.SetColor(ColorId, c);
        lineRenderer.SetPropertyBlock(propBlock);
    }

    public void UpdateTempLine(Vector2 screenMousePos)
    {
        if (!isSource || lineRenderer == null || Camera.main == null) return;

        ApplyWireColor();

        float distance = Vector3.Distance(Camera.main.transform.position, transform.position);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(screenMousePos.x, screenMousePos.y, distance)
        );

        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, worldPos);
    }

    public void ConfirmConnection(WireConnection target)
    {
        if (lineRenderer != null)
        {
            ApplyWireColor();
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, target.transform.position);
        }

        if (wireCollider != null) wireCollider.enabled = false;
        if (target.wireCollider != null) target.wireCollider.enabled = false;
    }

    public void CancelConnection()
    {
        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }
}