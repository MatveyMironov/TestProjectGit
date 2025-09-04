using UnityEngine;

public class MBRespawner : MonoBehaviour
{
    private Vector3 _spawnPoint;

    private void Awake()
    {
        _spawnPoint = transform.position;
    }

    public void Respawn()
    {
        transform.position = _spawnPoint;
    }
}
