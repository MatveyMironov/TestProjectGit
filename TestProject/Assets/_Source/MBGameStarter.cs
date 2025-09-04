using System;
using UnityEngine;

public class MBGameStarter : MonoBehaviour
{
    [SerializeField] private MBFlightController flightController;

    public bool IsGameStarted { get; private set; }

    public event Action OnGameStarted;

    public void StartGame()
    {
        flightController.IsFlying = true;

        IsGameStarted = true;

        OnGameStarted?.Invoke();
    }
}
