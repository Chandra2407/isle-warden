using System;
using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    [Header("Resource Manager")]
    [SerializeField] private int maxWoodCount = 1000;
    [SerializeField] private int currentWoodCount = 0;
    [SerializeField] private int maxStoneCount = 1000;
    [SerializeField] private int currentStoneCount = 0;

    public event Action<int> OnWoodChanged;
    public event Action<int> OnStoneChanged;
    public static GameManagerScript Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void AddWood(int amount)
    {
        currentWoodCount = Mathf.Clamp(
            currentWoodCount + amount, 0, maxWoodCount);

        OnWoodChanged?.Invoke(currentWoodCount);
    }

    public void AddStone(int amount)
    {
        currentStoneCount = Mathf.Clamp(
            currentStoneCount + amount, 0, maxStoneCount);

        OnStoneChanged?.Invoke(currentStoneCount);
    }

    public void RemoveWood(int amount)
    {
        currentWoodCount = Mathf.Clamp(
            currentWoodCount - amount, 0, maxWoodCount);

        OnWoodChanged?.Invoke(currentWoodCount);
    }

    public void RemoveStone(int amount)
    {
        currentStoneCount = Mathf.Clamp(
            currentStoneCount - amount, 0, maxStoneCount);

        OnStoneChanged?.Invoke(currentStoneCount);
    }

    public int GetCurrentWoodCount()
    {
        return currentWoodCount;
    }

    public int GetCurrentStoneCount()
    {
        return currentStoneCount;
    }
}