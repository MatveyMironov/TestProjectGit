using TMPro;
using UnityEngine;
using VContainer;

public class MBTriesUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI triesText;

    private MBTriesController _triesController;

    private void Start()
    {
        DisplayTries();

        _triesController.OnTresCountChanged += DisplayTries;
    }

    public void DisplayTries()
    {
        triesText.text = _triesController.RemainingTries.ToString();
    }

    [Inject]
    public void Setup(MBTriesController triesController)
    {
        _triesController = triesController;
    }
}
