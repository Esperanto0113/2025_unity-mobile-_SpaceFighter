using UnityEngine;

public class ShowGizumo : MonoBehaviour
{
    Color gizmoColor = Color.green;
    float gizmoRadius = 0.5f;

    void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, gizmoRadius);
    }
}
