using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WireConnection : MonoBehaviour
{
    public enum WireColor { Vermelho, Azul, Verde, Amarelo }
    public WireColor color;
    public bool isSource;

    private LineRenderer lineRenderer;
    private Collider wireCollider;

    void Awake()
    {
        wireCollider = GetComponent<Collider>();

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
        }
    }

    public void UpdateTempLine(Vector2 screenMousePos)
    {
        if (!isSource || lineRenderer == null || Camera.main == null) return;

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