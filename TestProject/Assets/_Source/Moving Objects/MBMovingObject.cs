using UnityEngine;

public class MBMovingObject : MonoBehaviour
{
    [SerializeField] private float verticalBorder;
    [SerializeField] private float verticalSpeed;

    [Space]
    [SerializeField] private float horizontalBorder;
    [SerializeField] private MBSpeedProvider _horizontalSpeedProvider;

    private bool _isMovingUp;

    private void Update()
    {
        Vector3 newPosition = Vector3.zero;
        newPosition.x = Mathf.MoveTowards(transform.position.x, horizontalBorder, _horizontalSpeedProvider.Speed * Time.deltaTime);

        if (_isMovingUp)
        {
            newPosition.y = Mathf.MoveTowards(transform.position.y, verticalBorder, verticalSpeed * Time.deltaTime);

            if(transform.position.y == verticalBorder)
            {
                _isMovingUp = false;
            }
        }
        else
        {
            newPosition.y = Mathf.MoveTowards(transform.position.y, -verticalBorder, verticalSpeed * Time.deltaTime);

            if (transform.position.y == -verticalBorder)
            {
                _isMovingUp = true;
            }
        }

        transform.position = newPosition;

        if (transform.position.x == horizontalBorder)
        {
            Destroy(gameObject);
        }
    }
}
