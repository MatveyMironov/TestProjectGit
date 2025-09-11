using UnityEngine;
using VContainer;

public class MBDyingObject : MonoBehaviour
{
    [Inject] private IGameController gameController;
    [Inject] private RespawnController respawner;

    public void Die()
    {
        gameController.FinishGame();
        respawner.Respawn();
    }
}
