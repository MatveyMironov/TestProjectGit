using UnityEngine;

public class MBMovingObjectsSpawner : MonoBehaviour
{
    [SerializeField] private float spawnPositionX;
    [SerializeField] private float minDistance;
    [SerializeField] private MBMovingObject[] movingObjectPrefabs = new MBMovingObject[0];
    [SerializeField] private Transform movingObjectsRoot;
    [SerializeField] private MBSpeedProvider horizontalSpeedProvider;

    private float _currentDistance;

    [Header("Randomization")]
    [SerializeField, Range(1, 100)] private int movingKillerDefaultChance;

    private int movingKillerCurrentChance = 100;

    private MBMovingObject _lastSpawnedObject;

    private void Update()
    {
        float distance = _currentDistance;

        if (_lastSpawnedObject != null)
        {
            distance = spawnPositionX - _lastSpawnedObject.transform.position.x;
        }

        if (distance >= _currentDistance)
        {
            SpawnObjectsWithChance();
        }
    }

    private void SpawnObjectsWithChance()
    {
        int value = Random.Range(1, 101);

        Debug.Log($"Value of {value} with chance {movingKillerCurrentChance}");

        if (value <= movingKillerCurrentChance)
        {
            SpawnObjectTypeWithChance();

            _currentDistance = minDistance;

            movingKillerCurrentChance = movingKillerDefaultChance;
        }
        else
        {
            _currentDistance += minDistance;

            movingKillerCurrentChance++;
        }
    }

    private void SpawnObjectTypeWithChance()
    {
        int index = Random.Range(0, movingObjectPrefabs.Length);
        SpawnObject(movingObjectPrefabs[index]);
    }

    private void SpawnObject(MBMovingObject movingObjectPrefab)
    {
        _lastSpawnedObject = Instantiate(movingObjectPrefab, new Vector3(spawnPositionX, 0.0f, 0.0f), Quaternion.identity, movingObjectsRoot);
        _lastSpawnedObject.Setup(horizontalSpeedProvider);
    }
}
