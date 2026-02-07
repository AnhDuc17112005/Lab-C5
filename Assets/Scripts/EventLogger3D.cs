using UnityEngine;

public class EventLogger3D : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        Debug.Log("[3D COLLISION] Hit: " + col.collider.name);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("[3D TRIGGER] Enter: " + other.name);
    }
}
