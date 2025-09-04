using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MBFlightController : MonoBehaviour
{
    [SerializeField] private float ascendAccelerartion;
    [SerializeField] private float fallAccelerartion;

    private Rigidbody2D _rigidbody;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            _rigidbody.linearVelocityY += ascendAccelerartion * Time.deltaTime;
        }
        else
        {
            _rigidbody.linearVelocityY += fallAccelerartion * Time.deltaTime;
        }
    }
}
