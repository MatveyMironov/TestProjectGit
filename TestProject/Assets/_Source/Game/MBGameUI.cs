using UnityEngine;

public class MBGameUI : MonoBehaviour
{
    [SerializeField] private MBGameController gameStarter;

    private void Start()
    {
        gameStarter.OnGameStarted += Hide;
        gameStarter.OnGameFinished += Show;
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
