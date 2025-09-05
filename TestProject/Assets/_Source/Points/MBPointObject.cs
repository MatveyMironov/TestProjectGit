using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MBPointObject : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.TryGetComponent(out MBPointsCollector pointsCollector))
        {
            pointsCollector.CollectPoints(1);

            Destroy(gameObject);
        }
    }
}
