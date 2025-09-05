using System;
using UnityEngine;

public class MBPointsCollector : MonoBehaviour
{
    public int CollectedPoints {  get; private set; }

    public event Action<int> OnPointsCountChanged;

    public void CollectPoints(int points)
    {
        CollectedPoints += points;

        OnPointsCountChanged?.Invoke(points);
    }

    public void ResetPoints()
    {
        int removedPoints = CollectedPoints;

        CollectedPoints = 0;

        OnPointsCountChanged?.Invoke(-removedPoints);
    }
}
