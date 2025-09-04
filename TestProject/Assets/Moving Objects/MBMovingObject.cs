using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MBMovingObject : MonoBehaviour
{
    [SerializeField] private float verticalBorder;
    [SerializeField] private float verticalSpeed;

    [Space]
    [SerializeField] private float horizontalBorder;
    [SerializeField] private MBSpeedProvider _horizontalSpeedProvider;

    private Rigidbody2D _rigidbody;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        _rigidbody.linearVelocityY = verticalSpeed;
    }

    private void Update()
    {
        _rigidbody.linearVelocityX = _horizontalSpeedProvider.Speed;

        if (transform.position.y >= verticalBorder)
        {
            _rigidbody.linearVelocityY = -verticalSpeed;
        }
        else if (transform.position.y <= -verticalBorder)
        {
            _rigidbody.linearVelocityY = verticalSpeed;
        }

        if (transform.position.x <= horizontalBorder)
        {
            Destroy(gameObject);
        }
    }
}
