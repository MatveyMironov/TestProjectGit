using UnityEngine;

public class MBDyingObject : MonoBehaviour
{
    [SerializeField] private MBTriesController triesController;
    [SerializeField] private MBRespawner respawner;

    public void Die()
    {
        Debug.Log("I died");

        triesController.SpendTry();
        respawner.Respawn();
    }
}
