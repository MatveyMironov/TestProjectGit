using UnityEngine;

public class MBGameStartUI : MonoBehaviour
{
    [SerializeField] private MBGameStarter gameStarter;

    private void Start()
    {
        gameStarter.OnGameStarted += Hide;
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
