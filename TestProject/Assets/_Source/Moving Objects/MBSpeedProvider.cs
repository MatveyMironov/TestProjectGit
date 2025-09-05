using UnityEngine;

public class MBSpeedProvider : MonoBehaviour
{
    [SerializeField] private float constantSpeed;

    public float Speed { get { return constantSpeed; } }
}
