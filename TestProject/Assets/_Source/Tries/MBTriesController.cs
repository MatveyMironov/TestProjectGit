using System;
using UnityEngine;

public class MBTriesController : MonoBehaviour
{
    [SerializeField] private int availableTries;

    [SerializeField] private MBGameController gameController;

    public int RemainingTries { get; private set; }

    public event Action OnTresCountChanged;

    private void Start()
    {
        ReturnTries();

        gameController.OnGameFinished += ReturnTries;
    }

    public void SpendTry()
    {
        RemainingTries--;

        OnTresCountChanged?.Invoke();

        if (RemainingTries <= 0)
        {
            gameController.FinishGame();
        }
    }

    private void ReturnTries()
    {
        RemainingTries = availableTries;

        OnTresCountChanged?.Invoke();
    }
}
