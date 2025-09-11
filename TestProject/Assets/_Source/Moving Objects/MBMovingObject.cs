using System;
using UnityEngine;
using VContainer;

public class MBMovingObject : MonoBehaviour
{
    [SerializeField] private float verticalSpeed;
    [SerializeField] private float upperBorder;
    [SerializeField] private float lowerBorder;

    [Space]
    [SerializeField] private float horizontalBorder;

    [Inject] private MBSpeedProvider _horizontalSpeedProvider;

    private bool _isMovingUp;

    public event Action OnObjectDestroyed;

    private void Update()
    {
        if (_horizontalSpeedProvider == null)
            return;

        Vector3 newPosition = Vector3.zero;

        newPosition.x = Mathf.MoveTowards(transform.position.x, horizontalBorder, _horizontalSpeedProvider.Speed * Time.deltaTime);

        if (_isMovingUp)
        {
            newPosition.y = Mathf.MoveTowards(transform.position.y, upperBorder, verticalSpeed * Time.deltaTime);

            if(transform.position.y == upperBorder)
            {
                _isMovingUp = false;
            }
        }
        else
        {
            newPosition.y = Mathf.MoveTowards(transform.position.y, lowerBorder, verticalSpeed * Time.deltaTime);

            if (transform.position.y == lowerBorder)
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

    private void OnDestroy()
    {
        OnObjectDestroyed?.Invoke();
    }

    public void Setup(MBSpeedProvider speedProvider)
    {
        _horizontalSpeedProvider = speedProvider;
    }
}
