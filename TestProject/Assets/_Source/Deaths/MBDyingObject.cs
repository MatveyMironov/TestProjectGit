using UnityEngine;

public class MBDyingObject : MonoBehaviour
{
    [SerializeField] private MBGameController gameController;
    [SerializeField] private MBRespawner respawner;

    public void Die()
    {
        gameController.FinishGame();
        respawner.Respawn();
    }
}
