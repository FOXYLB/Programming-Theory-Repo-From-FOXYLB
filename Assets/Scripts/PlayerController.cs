using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private Rigidbody _rb;
    private float _speed = 10;
    public float speed  //Encapsulation of player speed with preventing negative numbers
    {
        get { return _speed; }
        set
        {
            if (value < 0)
            {
                Debug.LogError("Can't set player speed a negative value");
            }
            else
            {
                _speed = value;
            }
        }
    }
    public float jumpPower;
    private bool onGround;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        onGround = true;
    }

    // Update is called once per frame
    void Update()
    {
        Controls(); //ABSTRACTION
        Jump(); //ABSTRACTION
    }

    void Controls()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        _rb.AddForce(Vector3.forward * speed * verticalInput, ForceMode.Acceleration);
        _rb.AddForce(Vector3.right * speed * horizontalInput, ForceMode.Acceleration);
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && onGround)
        {
            _rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            onGround = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            onGround = true;
        }
    }
}
