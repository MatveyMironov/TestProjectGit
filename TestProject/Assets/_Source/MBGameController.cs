using System;
using UnityEngine;

public class MBGameController : MonoBehaviour
{
    [SerializeField] private MBFlightController flightController;

    public bool IsGameStarted { get; private set; }

    public event Action OnGameStarted;
    public event Action OnGameFinished;

    public void StartGame()
    {
        if (IsGameStarted)
            return;

        flightController.IsFlying = true;

        IsGameStarted = true;

        OnGameStarted?.Invoke();
    }

    public void FinishGame()
    {
        if (!IsGameStarted)
            return;

        flightController.IsFlying = false;

        IsGameStarted = false;

        OnGameFinished?.Invoke();
    }
}
