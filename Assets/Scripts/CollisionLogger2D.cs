using UnityEngine;

public class CollisionLogger2D : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D col)
    {
        Debug.Log("[2D COLLISION] Hit: " + col.collider.name);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("[2D TRIGGER] Enter: " + other.name);
    }
}
