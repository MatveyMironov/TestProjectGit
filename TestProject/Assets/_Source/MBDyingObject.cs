using UnityEngine;

public class MBDyingObject : MonoBehaviour
{
    [SerializeField] private MBGameController gameController;
    [SerializeField] private MBRespawner respawner;

    public void Die()
    {
        Debug.Log("I died");

        respawner.Respawn();
        gameController.FinishGame();
    }
}
