using UnityEngine;

public class GameMap : MonoBehaviour
{
    [SerializeField, Min(1f)] private float width = 16f;
    [SerializeField, Min(1f)] private float height = 9f;

    public float Width => width;
    public float Height => height;

    public Vector2 Center => transform.position;

    public float MinX => Center.x - width / 2f;
    public float MaxX => Center.x + width / 2f;

    public float MinY => Center.y - height / 2f;
    public float MaxY => Center.y + height / 2f;
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(width, height, 0f)
        );
    }
}