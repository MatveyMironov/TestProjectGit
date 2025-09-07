using System.Collections;
using UnityEngine;

public class MBChaser : MonoBehaviour
{
    [SerializeField] private MBMovingObject movingObject;

    [Space]
    [SerializeField] private float chasingSpeed;
    [SerializeField] private float sencingDistance;
    [SerializeField] private float chasingDistance;

    private void Update()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, sencingDistance);

        foreach (Collider2D collider in colliders)
        {
            if (collider.TryGetComponent(out MBPointsCollector pointsCollector))
            {
                StartCoroutine(Chasing(pointsCollector.transform));
            }
        }
    }

    private IEnumerator Chasing(Transform target)
    {
        movingObject.enabled = false;

        while (true)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, chasingSpeed * Time.deltaTime);

            Vector3 vector = target.position - transform.position;

            if (vector.magnitude > chasingDistance)
            {
                movingObject.enabled = true;

                yield break;
            }

            yield return null;
        }
    }
}
