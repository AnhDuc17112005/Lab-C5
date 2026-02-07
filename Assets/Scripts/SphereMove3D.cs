using UnityEngine;

public class SphereMove3D : MonoBehaviour
{
    public float moveForce = 10f;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal"); // A D
        float v = Input.GetAxis("Vertical");   // W S

        Vector3 force = new Vector3(h, 0, v) * moveForce;
        rb.AddForce(force, ForceMode.Force);
    }
}
