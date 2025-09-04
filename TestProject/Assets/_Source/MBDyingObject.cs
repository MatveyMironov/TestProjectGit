using UnityEngine;

public class MBDyingObject : MonoBehaviour
{
    [SerializeField] private MBGameController gameController;

    public void Die()
    {
        Debug.Log("I died");

        gameController.FinishGame();
    }
}
