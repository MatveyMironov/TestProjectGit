using System;
using UnityEngine;

public class MBGameController : MonoBehaviour, IGameController
{
    [SerializeField] private MBFlightController flightController;
    [SerializeField] private MBMovingObjectsSpawner movingKillersSpawner;
    [SerializeField] private MBMovingObjectsSpawner pointsSpawner;
    [SerializeField] private MBPointsCollector pointsCollector;
    [SerializeField] private GameObject effectsObject;

    private GameController _gameController;
    private GameController GameController
    {
        get
        {
            _gameController ??= new(flightController, movingKillersSpawner, pointsSpawner, pointsCollector, effectsObject);

            return _gameController;
        }
    }

    public bool IsGameStarted => GameController.IsGameStarted;

    public event Action OnGameStarted
    {
        add { GameController.OnGameStarted += value; }
        remove { GameController.OnGameStarted -= value; }
    }

    public event Action OnGameFinished
    {
        add { GameController.OnGameStarted += value; }
        remove { GameController.OnGameStarted -= value; }
    }

    public void StartGame() => GameController.StartGame();

    public void FinishGame() => GameController.FinishGame();
}
