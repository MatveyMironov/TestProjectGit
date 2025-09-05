using UnityEngine;

public class MBKillingObject : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent(out MBDyingObject dyingObject))
        {
            dyingObject.Die();
        }
    }
}
