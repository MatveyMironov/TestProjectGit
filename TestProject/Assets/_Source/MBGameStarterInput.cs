using UnityEngine;

public class MBGameStarterInput : MonoBehaviour
{
    [SerializeField] private MBGameStarter gameStarter;

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            gameStarter.StartGame();
        }
    }
}
