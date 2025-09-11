using System;
using UnityEngine;
using VContainer;

public class GameController : IGameController
{
    private readonly MBFlightController _flightController;
    private readonly MBMovingObjectsSpawner _movingKillersSpawner;
    private readonly MBMovingObjectsSpawner _pointsSpawner;
    private readonly MBPointsCollector _pointsCollector;
    private readonly GameObject _effectsObject;

    [Inject]
    public GameController(MBFlightController flightController,
                          MBMovingObjectsSpawner movingKillersSpawner,
                          [Key(1)] MBMovingObjectsSpawner pointsSpawner,
                          MBPointsCollector pointsCollector,
                          GameObject effectsObject)
    {
        _flightController = flightController;
        _movingKillersSpawner = movingKillersSpawner;
        _pointsSpawner = pointsSpawner;
        _pointsCollector = pointsCollector;
        _effectsObject = effectsObject;
    }

    public bool IsGameStarted { get; private set; }

    public event Action OnGameStarted;
    public event Action OnGameFinished;

    public void StartGame()
    {
        if (IsGameStarted)
            return;

        _flightController.IsFlying = true;
        _movingKillersSpawner.StartSpawningObjects();
        _pointsSpawner.StartSpawningObjects();
        _effectsObject.SetActive(true);

        IsGameStarted = true;
        OnGameStarted?.Invoke();
    }

    public void FinishGame()
    {
        if (!IsGameStarted)
            return;

        _flightController.IsFlying = false;
        _movingKillersSpawner.StopSpawningObjects();
        _pointsSpawner.StopSpawningObjects();
        _effectsObject.SetActive(false);
        _pointsCollector.ResetPoints();

        IsGameStarted = false;
        OnGameFinished?.Invoke();
    }
}
