using UnityEngine;

public class MBGameControllerInputListener : MonoBehaviour
{
    [SerializeField] private MBGameController gameController;

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            gameController.StartGame();
        }
    }
}
