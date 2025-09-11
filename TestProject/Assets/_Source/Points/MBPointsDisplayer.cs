using TMPro;
using UnityEngine;
using VContainer;

public class MBPointsDisplayer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI collectedPointsText;

    [Inject] private MBPointsCollector _pointsCollector;

    private void Start()
    {
        DisplayCollectedPoints(0);

        _pointsCollector.OnPointsCountChanged += DisplayCollectedPoints;
    }

    private void DisplayCollectedPoints(int collectedPoints)
    {
        collectedPointsText.text = _pointsCollector.CollectedPoints.ToString();
    }
}
