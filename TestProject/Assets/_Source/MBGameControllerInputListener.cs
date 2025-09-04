using UnityEngine;

public class MBGameControllerInputListener : MonoBehaviour
{
    [SerializeField] private MBGameController gameController;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            gameController.StartGame();
        }
    }
}
