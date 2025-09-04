using TMPro;
using UnityEngine;

public class MBTriesUI : MonoBehaviour
{
    [SerializeField] private MBTriesController triesController;
    [SerializeField] private TextMeshProUGUI triesText;

    private void Start()
    {
        DisplayTries();

        triesController.OnTresCountChanged += DisplayTries;
    }

    public void DisplayTries()
    {
        triesText.text = triesController.RemainingTries.ToString();
    }
}
