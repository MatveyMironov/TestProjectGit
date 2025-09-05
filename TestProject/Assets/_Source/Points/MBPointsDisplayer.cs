using TMPro;
using UnityEngine;

public class MBPointsDisplayer : MonoBehaviour
{
    [SerializeField] private MBPointsCollector pointsCollector;
    [SerializeField] private TextMeshProUGUI collectedPointsText;

    private void Start()
    {
        DisplayCollectedPoints(0);

        pointsCollector.OnPointsCountChanged += DisplayCollectedPoints;
    }

    private void DisplayCollectedPoints(int collectedPoints)
    {
        collectedPointsText.text = pointsCollector.CollectedPoints.ToString();
    }
}
