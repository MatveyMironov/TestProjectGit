using System;
using UnityEngine;
using VContainer;

public class RespawnController
{
    private Transform _spawnPoint;
    private Transform respawnedTransform;

    [Inject]
    public RespawnController(Transform spawnPoint, Transform respawnedTransform)
    {
        _spawnPoint = spawnPoint ?? throw new ArgumentNullException(nameof(spawnPoint));
        this.respawnedTransform = respawnedTransform ?? throw new ArgumentNullException(nameof(respawnedTransform));
    }

    public void Respawn()
    {
        respawnedTransform.position = _spawnPoint.position;
    }
}
