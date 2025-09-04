using UnityEngine;

public class MBFlightController : MonoBehaviour
{
    [SerializeField] private float ascendAccelerartion;
    [SerializeField] private float fallAccelerartion;

    private float _speed;

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            _speed += ascendAccelerartion * Time.deltaTime;
        }
        else
        {
            _speed += fallAccelerartion * Time.deltaTime;
        }

        transform.position = new(transform.position.x, transform.position.y + _speed * Time.deltaTime, transform.position.z);
    }
}
