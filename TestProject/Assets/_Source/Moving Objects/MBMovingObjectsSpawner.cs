using System.Collections;
using System.Collections.Generic;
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

    private readonly List<MBMovingObject> _spawnedObjects = new();
    private MBMovingObject _lastSpawnedObject;

    private Coroutine _spawningObjects;

    public void StartSpawningObjects()
    {
        _spawningObjects = StartCoroutine(SpawningObjects());
    }

    public void StopSpawningObjects()
    {
        if (_spawningObjects != null)
        {
            StopCoroutine(_spawningObjects);
        }

        foreach (MBMovingObject movingObject in _spawnedObjects)
        {
            if (movingObject != null)
            {
                Destroy(movingObject.gameObject);
            }
        }

        _spawnedObjects.Clear();
    }

    private IEnumerator SpawningObjects()
    {
        while (true)
        {
            yield return null;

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
    }

    private void SpawnObjectsWithChance()
    {
        int value = Random.Range(1, 101);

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

        _lastSpawnedObject.OnObjectDestroyed += RemoveObjectFromList;
        _spawnedObjects.Add(_lastSpawnedObject);

        void RemoveObjectFromList()
        {
            _spawnedObjects.Remove(_lastSpawnedObject);
        }
    }
}
