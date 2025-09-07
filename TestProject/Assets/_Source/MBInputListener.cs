using UnityEngine;

public class MBInputListener : MonoBehaviour
{
    [SerializeField] private MBGameController gameController;
    [SerializeField] private MBFlightController flightController;

    [Space]
    [SerializeField] private KeyCode[] keyCodes = new KeyCode[0];

    private void Update()
    {
        bool hasInput = false;

        foreach (var key in keyCodes)
        {
            if (Input.GetKey(key))
            {
                hasInput = true;
            }
        }

        if (hasInput)
        {
            gameController.StartGame();
            flightController.IsAscending = true;
        }
        else
        {
            flightController.IsAscending = false;
        }
    }
}
