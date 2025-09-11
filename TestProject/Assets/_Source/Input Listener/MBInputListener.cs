using UnityEngine;
using VContainer;

public class MBInputListener : MonoBehaviour
{
    private IGameController _gameController;
    private MBFlightController _flightController;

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
            _gameController.StartGame();
            _flightController.IsAscending = true;
        }
        else
        {
            _flightController.IsAscending = false;
        }
    }

    [Inject]
    public void Setup(IGameController gameController, MBFlightController flightController)
    {
        _gameController = gameController;
        _flightController = flightController;
    }
}
