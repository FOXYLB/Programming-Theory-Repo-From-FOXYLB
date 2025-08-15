using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private Rigidbody _rb;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Controls();
    }

    void Controls()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        _rb.AddForce(Vector3.forward * speed * horizontalInput);
        _rb.AddForce(Vector3.right * speed * verticalInput);
    }
}
