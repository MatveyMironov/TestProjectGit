using System;
using UnityEngine;

public class MBGameController : MonoBehaviour
{
    [SerializeField] private MBFlightController flightController;
    [SerializeField] private MBMovingObjectsSpawner movingKillersSpawner;
    [SerializeField] private MBMovingObjectsSpawner pointsSpawner;

    public bool IsGameStarted { get; private set; }

    public event Action OnGameStarted;
    public event Action OnGameFinished;

    public void StartGame()
    {
        if (IsGameStarted)
            return;

        flightController.IsFlying = true;
        movingKillersSpawner.StartSpawningObjects();
        pointsSpawner.StartSpawningObjects();

        IsGameStarted = true;
        OnGameStarted?.Invoke();
    }

    public void FinishGame()
    {
        if (!IsGameStarted)
            return;

        flightController.IsFlying = false;
        movingKillersSpawner.StopSpawningObjects();
        pointsSpawner.StopSpawningObjects();

        IsGameStarted = false;
        OnGameFinished?.Invoke();
    }
}
