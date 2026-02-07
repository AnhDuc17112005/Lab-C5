using UnityEngine;

public class AddForce3D : MonoBehaviour
{
    public float force = 8f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(transform.forward * force, ForceMode.Impulse);
        }
    }
}
