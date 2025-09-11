using UnityEngine;
using VContainer;

public class MBGameUI : MonoBehaviour
{
    [SerializeField, Inject] private IGameController gameController;

    private void Start()
    {
        gameController.OnGameStarted += Hide;
        gameController.OnGameFinished += Show;
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
}
