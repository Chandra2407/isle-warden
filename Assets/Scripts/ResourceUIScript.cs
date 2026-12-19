using UnityEngine;
using UnityEngine.UI;

public class ResourceUI : MonoBehaviour
{
    [SerializeField] private GameManagerScript gameManager;
    [SerializeField] private ResourceType resourceType;

    private Text resourceText;

    private void Awake()
    {
        resourceText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        if (gameManager == null)
            return;

        if (resourceType == ResourceType.Wood)
            gameManager.OnWoodChanged += UpdateResourceText;
        else
            gameManager.OnStoneChanged += UpdateResourceText;
    }

    private void Start()
    {
        UpdateResourceText(
            resourceType == ResourceType.Wood
                ? gameManager.GetCurrentWoodCount()
                : gameManager.GetCurrentStoneCount()
        );
    }

    private void OnDisable()
    {
        if (gameManager == null)
            return;

        if (resourceType == ResourceType.Wood)
            gameManager.OnWoodChanged -= UpdateResourceText;
        else
            gameManager.OnStoneChanged -= UpdateResourceText;
    }

    private void UpdateResourceText(int amount)
    {
        resourceText.text = amount.ToString();
    }
}

public enum ResourceType
{
    Wood,
    Stone
}