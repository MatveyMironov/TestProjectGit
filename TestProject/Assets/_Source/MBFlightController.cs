using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MBFlightController : MonoBehaviour
{
    [SerializeField] private float ascendAccelerartion;
    [SerializeField] private float fallAccelerartion;

    private Rigidbody2D _rigidbody;

    public bool IsFlying { get; set; }
    public bool IsAscending { get; set; }

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (!IsFlying)
            return;

        if (IsAscending)
        {
            _rigidbody.linearVelocityY += ascendAccelerartion * Time.deltaTime;
        }
        else
        {
            _rigidbody.linearVelocityY += fallAccelerartion * Time.deltaTime;
        }
    }
}
