using System;

public interface IGameController
{
    public bool IsGameStarted { get; }

    public event Action OnGameStarted;
    public event Action OnGameFinished;

    public void StartGame();

    public void FinishGame();
}
